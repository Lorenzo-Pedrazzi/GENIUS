using EBatchConsole.Data;
using EBatchConsole.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EBatchConsole.Services;

public record UtenteRow(
    string Id, string Nome, string Email, string Ruolo, string Stato,
    DateTime? UltimoAccesso, string? ClienteId);

public interface IUtentiService
{
    Task<List<UtenteRow>> ListAsync();
    Task<ApplicationUser?> GetAsync(string id);
    Task<(bool Ok, string? Error, string? TempPassword)> InvitaAsync(
        string email, string nome, string ruolo, string? clienteId, string? messaggio);
    Task UpdateAsync(string id, string nome, string ruolo, string? clienteId, string stato);
    Task ToggleStatoAsync(string id);
    Task<string?> ResetPasswordAsync(string id);
    Task DeleteAsync(string id);
}

public class UtentiService(
    ApplicationDbContext db,
    UserManager<ApplicationUser> users,
    IAuditService audit,
    IAppEmailSender mail) : IUtentiService
{
    public async Task<List<UtenteRow>> ListAsync() =>
        await db.Users.AsNoTracking()
            .OrderBy(u => u.DisplayName)
            .Select(u => new UtenteRow(u.Id, u.DisplayName, u.Email!, u.Ruolo, u.Stato, u.UltimoAccesso, u.ClienteId))
            .ToListAsync();

    public Task<ApplicationUser?> GetAsync(string id) => users.FindByIdAsync(id);

    public async Task<(bool, string?, string?)> InvitaAsync(
        string email, string nome, string ruolo, string? clienteId, string? messaggio)
    {
        if (await users.FindByEmailAsync(email) is not null)
            return (false, "Esiste già un utente con questa email", null);

        // password temporanea generata casuale (l'utente la cambierà al primo accesso)
        var tempPwd = $"EB-{Guid.NewGuid().ToString()[..8]}";

        var u = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            DisplayName = nome,
            Ruolo = ruolo,
            ClienteId = clienteId,
            Stato = "invitato",
        };
        var res = await users.CreateAsync(u, tempPwd);
        if (!res.Succeeded)
            return (false, string.Join("; ", res.Errors.Select(e => e.Description)), null);
        await users.AddToRoleAsync(u, ruolo);
        await audit.LogAsync("CREATE", $"Invitato utente {email} con ruolo {ruolo}");

        var body = $@"<p>Sei stato invitato a EBATCH Console come <b>{ruolo}</b>.</p>
<p>Username: <code>{email}</code><br/>Password temporanea: <code>{tempPwd}</code></p>
{(string.IsNullOrEmpty(messaggio) ? "" : $"<blockquote>{System.Net.WebUtility.HtmlEncode(messaggio)}</blockquote>")}
<p>Accedi su <a href=""https://localhost:5001/Account/Login"">EBATCH Console</a> e cambia subito la password.</p>";
        await mail.SendAsync(email, "Invito a EBATCH Console", body);

        return (true, null, tempPwd);
    }

    public async Task UpdateAsync(string id, string nome, string ruolo, string? clienteId, string stato)
    {
        var u = await users.FindByIdAsync(id);
        if (u is null) return;
        var oldRuolo = u.Ruolo;
        u.DisplayName = nome;
        u.Ruolo = ruolo;
        u.ClienteId = string.IsNullOrEmpty(clienteId) ? null : clienteId;
        u.Stato = stato;
        await users.UpdateAsync(u);

        if (oldRuolo != ruolo)
        {
            await users.RemoveFromRoleAsync(u, oldRuolo);
            await users.AddToRoleAsync(u, ruolo);
        }
        await audit.LogAsync("UPDATE", $"Aggiornato utente {u.Email} (ruolo: {ruolo}, stato: {stato})");
    }

    public async Task ToggleStatoAsync(string id)
    {
        var u = await users.FindByIdAsync(id);
        if (u is null) return;
        u.Stato = u.Stato == "sospeso" ? "attivo" : "sospeso";
        await users.UpdateAsync(u);
        await audit.LogAsync("UPDATE",
            $"Utente {u.Email} ora {u.Stato.ToUpperInvariant()}",
            u.Stato == "sospeso" ? "warn" : "info");
    }

    public async Task<string?> ResetPasswordAsync(string id)
    {
        var u = await users.FindByIdAsync(id);
        if (u is null) return null;
        var tempPwd = $"EB-{Guid.NewGuid().ToString()[..8]}";
        var token = await users.GeneratePasswordResetTokenAsync(u);
        var res = await users.ResetPasswordAsync(u, token, tempPwd);
        if (!res.Succeeded) return null;
        await audit.LogAsync("UPDATE", $"Reset password per utente {u.Email}", "warn");
        await mail.SendAsync(u.Email!, "EBATCH · Password reimpostata",
            $"<p>La tua password EBATCH è stata reimpostata.</p>" +
            $"<p>Nuova password temporanea: <code>{tempPwd}</code></p>" +
            $"<p>Accedi e cambiala immediatamente.</p>");
        return tempPwd;
    }

    public async Task DeleteAsync(string id)
    {
        var u = await users.FindByIdAsync(id);
        if (u is null) return;
        var email = u.Email;
        await users.DeleteAsync(u);
        await audit.LogAsync("DELETE", $"Eliminato utente {email}", "warn");
    }
}
