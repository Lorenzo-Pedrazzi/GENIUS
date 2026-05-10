using EBatchConsole.Data;
using EBatchConsole.Domain;
using EBatchConsole.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace EBatchConsole.Api;

/// <summary>
/// Informazioni generali. PDF Api §"Informazioni generali":
///   Effettuato una volta al giorno dopo il login.
///   Input: versione di Ebatch, versione PLC, versione hardware PLC, data ultimo backup locale.
///   Output: 200 con eventuale versione di ebatch/plc da aggiornare.
/// </summary>
[ApiController]
[Route("api/v1/info")]
[Authorize(AuthenticationSchemes = "Bearer", Roles = "Impianto")]
[EnableRateLimiting("ApiGeneral")]
public class InfoApiController(ApplicationDbContext db, IAuditService audit) : ControllerBase
{
    public record InfoRequest(
        string EbatchVer,
        string PlcVer,
        string PlcHwVersion,
        DateTime? UltimoBackupLocale);

    public record InfoResponse(
        bool AggiornamentoDisponibile,
        string? VersioneEbatchTarget,
        string? VersionePlcTarget,
        DateTime? UltimaScadenzaBackup);

    [HttpPost]
    public async Task<IActionResult> Daily([FromBody] InfoRequest req)
    {
        if (req is null) return BadRequest();
        var impId = User.FindFirst("impiantoId")?.Value;
        if (string.IsNullOrEmpty(impId)) return Unauthorized();
        var imp = await db.Impianti.FindAsync(impId);
        if (imp is null) return NotFound();

        // valida formati versione (semver-ish)
        if (!IsSemverIsh(req.EbatchVer) || !IsSemverIsh(req.PlcVer))
            return BadRequest(new { error = "version_format_invalid" });

        // Aggiorna le versioni correnti sull'impianto.
        imp.EbatchVer = req.EbatchVer;
        imp.PlcVer = req.PlcVer;
        imp.PlcHwVersion = req.PlcHwVersion;
        if (req.UltimoBackupLocale is not null)
            imp.UltimoBackupLocaleConfermato = req.UltimoBackupLocale.Value.ToUniversalTime();
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Info giornaliere impianto {impId}: ebatch={req.EbatchVer} plc={req.PlcVer}");

        // Cerca la versione più recente nei catalogi (qui mock: confronto stringa).
        var latestEb = await db.VersioniRelease.AsNoTracking()
            .Where(v => v.ImpiantoId == impId && v.Kind == "eb")
            .OrderByDescending(v => v.Data).Select(v => v.Versione).FirstOrDefaultAsync();
        var latestPlc = await db.VersioniRelease.AsNoTracking()
            .Where(v => v.ImpiantoId == impId && v.Kind == "plc")
            .OrderByDescending(v => v.Data).Select(v => v.Versione).FirstOrDefaultAsync();

        var aggiornaEb = latestEb is not null && latestEb != req.EbatchVer ? latestEb : null;
        var aggiornaPlc = latestPlc is not null && latestPlc != req.PlcVer ? latestPlc : null;

        return Ok(new InfoResponse(
            AggiornamentoDisponibile: aggiornaEb is not null || aggiornaPlc is not null,
            VersioneEbatchTarget: aggiornaEb,
            VersionePlcTarget: aggiornaPlc,
            UltimaScadenzaBackup: imp.UltimoBackupLocaleConfermato));
    }

    private static bool IsSemverIsh(string v) =>
        !string.IsNullOrWhiteSpace(v) && v.Count(c => c == '.') >= 1 && v.Length <= 32;
}
