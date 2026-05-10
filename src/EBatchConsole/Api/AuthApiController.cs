using EBatchConsole.Data;
using EBatchConsole.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace EBatchConsole.Api;

/// <summary>
/// Endpoint API per impianti EBATCH installati. Specifica PDF "Api".
/// Autenticazione "macchina-macchina" tramite LDK + numero commessa → JWT.
/// </summary>
[ApiController]
[Route("api/v1/auth")]
[AllowAnonymous]
[EnableRateLimiting("ApiAuthLogin")]
public class AuthApiController(
    ApplicationDbContext db,
    IImpiantiService impianti,
    IClientiService clienti,
    IJwtService jwt,
    IAuditService audit) : ControllerBase
{
    public record LoginRequest(string Ldk, string Commessa);
    public record LoginResponse(string Token, DateTime EsipraIl, string ImpiantoId, string ClienteId);

    /// <summary>POST /api/v1/auth/login — input: LDK + numero commessa.</summary>
    /// <remarks>
    /// Codici risposta:
    ///   200 — token JWT, durata 24h
    ///   400 — dati mancanti o invalidi
    ///   401 — LDK non riconosciuto
    ///   403 — utente disabilitato (impianto bloccato) o licenza ceduta/scaduta o cliente bloccato
    ///   404 — cliente non trovato
    ///   409 — sessione già attiva (un altro token JWT è ancora valido per questa licenza)
    ///   429 — troppe richieste (rate-limited)
    /// </remarks>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        if (string.IsNullOrWhiteSpace(req?.Ldk) || string.IsNullOrWhiteSpace(req.Commessa))
            return BadRequest(new { error = "ldk_or_commessa_missing" });

        var lic = await db.Licenze.FirstOrDefaultAsync(l => l.Ldk == req.Ldk);
        if (lic is null)
        {
            await audit.LogAsync("LOGIN_FAIL", $"API login: LDK '{req.Ldk}' non trovato", "error");
            return Unauthorized(new { error = "ldk_unknown" });
        }
        if (lic.Stato == "ceduta")
            return StatusCode(403, new { error = "license_revoked" });
        if (lic.Stato == "scaduta")
            return StatusCode(403, new { error = "license_expired" });

        var impId = lic.Impianti.FirstOrDefault();
        if (string.IsNullOrEmpty(impId))
            return NotFound(new { error = "impianto_not_found" });

        var imp = await impianti.GetAsync(impId);
        var cl = await clienti.GetAsync(lic.ClienteId);
        if (imp is null || cl is null)
            return NotFound(new { error = "cliente_or_impianto_not_found" });

        if (imp.Bloccato)
            return StatusCode(403, new { error = "impianto_bloccato", motivo = imp.MotivoBlocco });
        if (cl.Bloccato)
            return StatusCode(403, new { error = "cliente_bloccato", motivo = cl.MotivoBlocco });

        // 409 — sessione già attiva (PDF Api: "utente già loggato, sessione già attiva")
        if (lic.SessioneAttivaJti is not null
            && lic.SessioneScadeIl is not null
            && lic.SessioneScadeIl > DateTime.UtcNow)
        {
            await audit.LogAsync("LOGIN_FAIL",
                $"API login {imp.Id}: sessione già attiva (scade {lic.SessioneScadeIl:o})", "warn");
            return Conflict(new
            {
                error = "session_already_active",
                sessioneScadeIl = lic.SessioneScadeIl,
                sessioneInizioUtc = lic.SessioneInizioUtc,
            });
        }

        var (token, jti, esipraIl) = jwt.EmettiTokenImpiantoConJti(req.Ldk, imp.Id, cl.Id, req.Commessa);
        lic.SessioneAttivaJti = jti;
        lic.SessioneInizioUtc = DateTime.UtcNow;
        lic.SessioneScadeIl = esipraIl;
        await db.SaveChangesAsync();

        await audit.LogAsync("LOGIN", $"API login impianto {imp.Id} commessa {req.Commessa}");
        await impianti.SegnaOnlineAsync(imp.Id);

        return Ok(new LoginResponse(token, esipraIl, imp.Id, cl.Id));
    }
}
