using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace EBatchConsole.Services;

/// <summary>
/// Helper "scoped" che ritorna l'Identity user id dell'utente Blazor corrente.
/// Estrae l'id direttamente dai claims (NameIdentifier) senza interrogare il DB,
/// per evitare concorrenza sul DbContext condiviso quando più componenti del
/// circuit Blazor lo invocano in parallelo.
/// </summary>
public interface IUserIdProvider
{
    /// <summary>Identity user id della persona loggata (null se non autenticata).</summary>
    Task<string?> GetUserIdAsync();
    /// <summary>Username (parte locale dell'email) per audit/log.</summary>
    Task<string> GetShortUserNameAsync();
}

public class UserIdProvider(AuthenticationStateProvider authState) : IUserIdProvider
{
    public async Task<string?> GetUserIdAsync()
    {
        var s = await authState.GetAuthenticationStateAsync();
        var p = s.User;
        if (p?.Identity?.IsAuthenticated != true) return null;
        return p.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? p.FindFirstValue("sub");
    }

    public async Task<string> GetShortUserNameAsync()
    {
        var s = await authState.GetAuthenticationStateAsync();
        var name = s.User?.Identity?.Name ?? "";
        return name.Contains('@') ? name[..name.IndexOf('@')] : name;
    }
}
