using EBatchConsole.Data;
using EBatchConsole.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace EBatchConsole.Api;

/// <summary>
/// Workflow di collaudo (PDF Api §"Inizio collaudo" + §"Attivazione licenza/Fine collaudo").
/// </summary>
[ApiController]
[Route("api/v1/collaudo")]
[Authorize(AuthenticationSchemes = "Bearer", Roles = "Impianto")]
[EnableRateLimiting("ApiGeneral")]
public class CollaudoApiController(
    ApplicationDbContext db,
    IIntegrationStubsService integrations,
    IAuditService audit) : ControllerBase
{
    public record InizioRequest(DateTime DataOraInizio);
    public record FineRequest(DateTime DataOraFine, string Ldk);

    [HttpPost("start")]
    public async Task<IActionResult> Inizio([FromBody] InizioRequest req)
    {
        if (req is null || req.DataOraInizio == default)
            return BadRequest(new { error = "datetime_missing" });

        var ldk = User.FindFirst("ldk")?.Value;
        if (string.IsNullOrEmpty(ldk))
            return Unauthorized();

        var lic = await db.Licenze.FirstOrDefaultAsync(l => l.Ldk == ldk);
        if (lic is null) return Unauthorized();

        if (lic.InizioCollaudoUtc is not null && !lic.CollaudoCompletato)
            return Conflict(new { error = "collaudo_already_started", inizio = lic.InizioCollaudoUtc });
        if (lic.CollaudoCompletato)
            return Conflict(new { error = "collaudo_already_completed", fine = lic.FineCollaudoUtc });

        lic.InizioCollaudoUtc = req.DataOraInizio.ToUniversalTime();
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Inizio collaudo licenza {lic.Id} (LDK {ldk})");
        return Ok();
    }

    /// <summary>POST /api/v1/collaudo/end — fine collaudo = attivazione licenza.</summary>
    [HttpPost("end")]
    public async Task<IActionResult> Fine([FromBody] FineRequest req)
    {
        if (req is null || string.IsNullOrEmpty(req.Ldk))
            return BadRequest(new { error = "ldk_missing" });

        var ldkClaim = User.FindFirst("ldk")?.Value;
        if (ldkClaim != req.Ldk)
            return BadRequest(new { error = "ldk_mismatch" });

        var lic = await db.Licenze.FirstOrDefaultAsync(l => l.Ldk == req.Ldk);
        if (lic is null) return BadRequest(new { error = "ldk_not_found" });

        // 403 — utente senza permessi per attivare licenza (es. nessun contratto di licenza attivo).
        // Spec PDF Api §"Attivazione licenza" — 403 forbidden se non c'è un contratto di licenza.
        var impPrim = lic.Impianti.FirstOrDefault();
        if (string.IsNullOrEmpty(impPrim))
            return StatusCode(403, new { error = "no_active_contract" });
        var hasContrattoLic = await db.Contratti.AnyAsync(c =>
            c.ImpiantoId == impPrim &&
            c.TipoCanonico == "licenza" &&
            (c.Stato == "attivo" || c.Stato == "in scadenza"));
        if (!hasContrattoLic)
            return StatusCode(403, new { error = "no_active_contract" });

        if (lic.InizioCollaudoUtc is null)
            return Conflict(new { error = "collaudo_not_started" });
        if (lic.CollaudoCompletato)
            return Conflict(new { error = "collaudo_already_completed" });

        lic.FineCollaudoUtc = req.DataOraFine.ToUniversalTime();
        lic.CollaudoCompletato = true;
        // attivazione licenza: estende la scadenza di 12 mesi dal fine collaudo
        var fine = DateOnly.FromDateTime(lic.FineCollaudoUtc.Value);
        if (lic.DataAttivazione == default) lic.DataAttivazione = fine;
        if (lic.DataScadenza < fine.AddYears(1)) lic.DataScadenza = fine.AddYears(1);
        lic.Stato = "attiva";
        await db.SaveChangesAsync();
        await audit.LogAsync("CONTRACT", $"Attivazione licenza {lic.Id} (fine collaudo) — nuova scadenza {lic.DataScadenza}");
        // Notifica TSE (best-effort: stub se non configurato)
        await integrations.NotificaTseAttivazioneLicenzaAsync(lic.Id);
        return Ok(new { lic.DataScadenza });
    }
}
