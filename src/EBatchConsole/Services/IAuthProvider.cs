using EBatchConsole.Data;
using EBatchConsole.Domain;
using Microsoft.AspNetCore.Identity;
using Novell.Directory.Ldap;

namespace EBatchConsole.Services;

/// <summary>Esito di un tentativo di autenticazione utente.</summary>
public record AuthResult(bool Success, string? Error, ApplicationUser? User, string Provider);

public interface IAuthProvider
{
    /// <summary>Tentativo di login con email/userPrincipalName + password.</summary>
    Task<AuthResult> AuthenticateAsync(string username, string password);
}

/// <summary>
/// Composito: prova il provider primario (in base a config Auth:Mode) con fallback secondario.
/// Modalità:
///   - "Local" (default dev): solo Identity locale.
///   - "Ad" (prod, da spec): solo AD.
///   - "AdWithLocalFallback": prova AD, se non disponibile o utente non in AD usa Identity.
/// </summary>
public class CompositeAuthProvider(
    IConfiguration cfg,
    LocalAuthProvider local,
    LdapAuthProvider ldap,
    ILogger<CompositeAuthProvider> log) : IAuthProvider
{
    private string Mode => cfg["Auth:Mode"] ?? "Local";

    public async Task<AuthResult> AuthenticateAsync(string username, string password)
    {
        switch (Mode)
        {
            case "Ad":
                return await ldap.AuthenticateAsync(username, password);

            case "AdWithLocalFallback":
                var adResult = await ldap.AuthenticateAsync(username, password);
                if (adResult.Success) return adResult;
                log.LogInformation("AD auth failed for {User}, fallback su Identity locale", username);
                return await local.AuthenticateAsync(username, password);

            case "Local":
            default:
                return await local.AuthenticateAsync(username, password);
        }
    }
}

/// <summary>Auth via ASP.NET Core Identity (utenti seedati nel DB).</summary>
public class LocalAuthProvider(
    UserManager<ApplicationUser> users,
    SignInManager<ApplicationUser> signIn) : IAuthProvider
{
    public async Task<AuthResult> AuthenticateAsync(string username, string password)
    {
        var u = await users.FindByEmailAsync(username) ?? await users.FindByNameAsync(username);
        if (u is null) return new(false, "Utente non trovato", null, "local");
        if (u.Bloccato) return new(false, "Utente bloccato", null, "local");
        if (u.Stato == "sospeso") return new(false, "Utente sospeso", null, "local");

        var ok = await signIn.CheckPasswordSignInAsync(u, password, lockoutOnFailure: false);
        if (!ok.Succeeded) return new(false, "Credenziali non valide", null, "local");

        u.ProviderAuth = "local";
        u.UltimoAccesso = DateTime.UtcNow;
        await users.UpdateAsync(u);
        return new(true, null, u, "local");
    }
}

/// <summary>
/// Auth via LDAP/AD. Bind con userPrincipalName (es. mario.rossi@elettrondata.local).
/// Se l'utente non esiste localmente lo crea con DisplayName = CN AD e ruolo = Viewer
/// (un Admin lo promuoverà via UI).
/// </summary>
public class LdapAuthProvider(
    IConfiguration cfg,
    UserManager<ApplicationUser> users,
    RoleManager<IdentityRole> roles,
    ILogger<LdapAuthProvider> log) : IAuthProvider
{
    private string Server => cfg["Auth:Ad:Server"] ?? "";
    private int Port => int.TryParse(cfg["Auth:Ad:Port"], out var p) ? p : 389;
    private bool UseSsl => bool.TryParse(cfg["Auth:Ad:UseSsl"], out var s) && s;
    private string BaseDn => cfg["Auth:Ad:BaseDn"] ?? "";
    private string UpnSuffix => cfg["Auth:Ad:UpnSuffix"] ?? "";

    public async Task<AuthResult> AuthenticateAsync(string username, string password)
    {
        if (string.IsNullOrEmpty(Server))
            return new(false, "AD non configurato", null, "ad");

        var upn = username.Contains('@') ? username : $"{username}{UpnSuffix}";

        try
        {
            using var conn = new LdapConnection { SecureSocketLayer = UseSsl };
            await conn.ConnectAsync(Server, Port);
            await conn.BindAsync(upn, password);

            string? displayName = null, mail = null, dn = null;
            var groups = new List<string>();
            var search = await conn.SearchAsync(
                BaseDn,
                LdapConnection.ScopeSub,
                $"(userPrincipalName={LdapEscape(upn)})",
                new[] { "displayName", "mail", "memberOf" },
                false);
            await foreach (var entry in search)
            {
                dn = entry.Dn;
                displayName = entry.Get("displayName")?.StringValue;
                mail = entry.Get("mail")?.StringValue;
                var member = entry.Get("memberOf");
                if (member is not null)
                    foreach (var v in member.StringValueArray) groups.Add(v);
            }

            // Up-sert utente locale per associargli ruoli/preferenze
            var u = await users.FindByEmailAsync(mail ?? upn);
            if (u is null)
            {
                u = new ApplicationUser
                {
                    UserName = mail ?? upn,
                    Email = mail ?? upn,
                    EmailConfirmed = true,
                    DisplayName = displayName ?? upn,
                    Ruolo = MapRoleFromGroups(groups),
                    Stato = "attivo",
                    DnAd = dn,
                    ProviderAuth = "ad",
                };
                var created = await users.CreateAsync(u);
                if (!created.Succeeded)
                    return new(false, string.Join("; ", created.Errors.Select(e => e.Description)), null, "ad");
                if (!await roles.RoleExistsAsync(u.Ruolo))
                    await roles.CreateAsync(new IdentityRole(u.Ruolo));
                await users.AddToRoleAsync(u, u.Ruolo);
            }
            else
            {
                if (u.Bloccato) return new(false, "Utente bloccato", null, "ad");
                u.DnAd = dn;
                u.ProviderAuth = "ad";
                u.UltimoAccesso = DateTime.UtcNow;
                await users.UpdateAsync(u);
            }

            return new(true, null, u, "ad");
        }
        catch (LdapException ex) when (ex.ResultCode == LdapException.InvalidCredentials)
        {
            return new(false, "Credenziali AD non valide", null, "ad");
        }
        catch (Exception ex)
        {
            log.LogWarning(ex, "AD auth fallita per {User}", upn);
            return new(false, $"AD non raggiungibile: {ex.Message}", null, "ad");
        }
    }

    private static string LdapEscape(string s) =>
        s.Replace("\\", "\\5c").Replace("(", "\\28").Replace(")", "\\29").Replace("*", "\\2a").Replace("\0", "\\00");

    /// <summary>Mappa euristica gruppi AD → ruolo applicativo.</summary>
    private static string MapRoleFromGroups(List<string> dnGroups)
    {
        var blob = string.Join("|", dnGroups).ToLowerInvariant();
        if (blob.Contains("admin"))           return Ruoli.Admin;
        if (blob.Contains("commerciale"))     return Ruoli.Commerciale;
        if (blob.Contains("amministrazione")) return Ruoli.Amministrazione;
        if (blob.Contains("produzione"))      return Ruoli.Produzione;
        if (blob.Contains("postvendita"))     return Ruoli.Postvendita;
        if (blob.Contains("tecnico"))         return Ruoli.Tecnico;
        if (blob.Contains("cliente"))         return Ruoli.Cliente;
        return Ruoli.Viewer;
    }
}
