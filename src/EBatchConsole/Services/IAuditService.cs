using EBatchConsole.Data;
using EBatchConsole.Domain;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Http;

namespace EBatchConsole.Services;

public interface IAuditService
{
    Task LogAsync(string azione, string dettaglio, string livello = "info");
    Task LoginAsync(string email);
    Task LoginFailAsync(string email);
    Task LogoutAsync(string email);
}

public class AuditService(
    ApplicationDbContext db,
    AuthenticationStateProvider authState,
    IHttpContextAccessor http) : IAuditService
{
    public async Task LogAsync(string azione, string dettaglio, string livello = "info")
    {
        var user = await CurrentUserShortAsync();
        db.LogSito.Add(new LogSitoEntry
        {
            Ts = DateTime.UtcNow,
            Livello = livello,
            Azione = azione,
            Utente = user,
            Dettaglio = dettaglio,
            Ip = ClientIp(),
        });
        await db.SaveChangesAsync();
    }

    public Task LoginAsync(string email) =>
        AddRaw("LOGIN", $"Login utente {email}", "info", email);

    public Task LoginFailAsync(string email) =>
        AddRaw("LOGIN_FAIL", $"Tentativo di login fallito per {email}", "error", email);

    public Task LogoutAsync(string email) =>
        AddRaw("LOGOUT", $"Logout utente {email}", "info", email);

    private async Task AddRaw(string azione, string dettaglio, string livello, string utenteShort)
    {
        db.LogSito.Add(new LogSitoEntry
        {
            Ts = DateTime.UtcNow,
            Livello = livello,
            Azione = azione,
            Utente = ShortName(utenteShort),
            Dettaglio = dettaglio,
            Ip = ClientIp(),
        });
        await db.SaveChangesAsync();
    }

    private async Task<string> CurrentUserShortAsync()
    {
        try
        {
            var st = await authState.GetAuthenticationStateAsync();
            var email = st.User?.Identity?.Name
                ?? st.User?.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value
                ?? "sistema";
            return ShortName(email);
        }
        catch { return "sistema"; }
    }

    private static string ShortName(string email)
    {
        var at = email.IndexOf('@');
        return at > 0 ? email[..at] : email;
    }

    private string ClientIp()
    {
        var ctx = http.HttpContext;
        if (ctx is null) return "—";
        var fwd = ctx.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrEmpty(fwd)) return fwd.Split(',')[0].Trim();
        return ctx.Connection.RemoteIpAddress?.ToString() ?? "—";
    }
}
