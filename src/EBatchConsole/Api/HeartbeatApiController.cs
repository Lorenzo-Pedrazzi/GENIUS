using EBatchConsole.Data;
using EBatchConsole.Domain;
using EBatchConsole.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace EBatchConsole.Api;

/// <summary>
/// Heartbeat dell'impianto. Spec PDF "Api" §Heartbeat:
/// Output: enum operazioni richieste dal server (LDK refresh, cfg update, backup locale,
/// backup speciale, log, anomalie, disco di servizio). I flag sono one-shot:
/// dopo l'ack vengono azzerati.
/// </summary>
[ApiController]
[Route("api/v1/heartbeat")]
[Authorize(AuthenticationSchemes = "Bearer", Roles = "Impianto")]
[EnableRateLimiting("ApiGeneral")]
public class HeartbeatApiController(
    ApplicationDbContext db,
    IImpiantiService impianti,
    ILicenzeService licenze,
    IAnomalieService anomalie,
    IAuditService audit,
    DateProvider now) : ControllerBase
{
    /// <summary>Tipi di operazione richiesta — corrispondono ai 7 punti della spec PDF.</summary>
    public enum OperazioneRichiesta
    {
        LdkUpdate = 1,
        ConfigUpdate = 2,
        BackupLocale = 3,
        BackupSpeciale = 4,
        LogCliente = 5,
        Anomalie = 6,
        DiscoServizio = 7,
    }

    public record HeartbeatResponse(
        string ImpiantoId,
        DateTime ServerUtc,
        bool Bloccato,
        string? MotivoBlocco,
        List<OperazioneRichiesta> RichiesteAttive,
        string? LdkAggiornato,
        string? RicettaJson);

    [HttpGet]
    public async Task<IActionResult> Pulse()
    {
        var impId = User.FindFirst("impiantoId")?.Value;
        var ldkClaim = User.FindFirst("ldk")?.Value;
        if (string.IsNullOrEmpty(impId) || string.IsNullOrEmpty(ldkClaim))
            return Unauthorized();

        var imp = await db.Impianti.FindAsync(impId);
        var lic = await db.Licenze.FirstOrDefaultAsync(l => l.Ldk == ldkClaim);
        if (imp is null || lic is null) return Unauthorized();

        await impianti.SegnaOnlineAsync(impId);

        var richieste = new List<OperazioneRichiesta>();

        // 1. LDK update se la licenza è scaduta ma c'è un nuovo LDK pagato
        //    (qui nel mock: nessun rotation, ma manteniamo lo slot).
        // 2. Config update se ricetta è cambiata (assumiamo sempre pushing della ricetta corrente).
        if (!string.IsNullOrEmpty(imp.RicettaJson))
            richieste.Add(OperazioneRichiesta.ConfigUpdate);

        if (imp.ReqBackupLocale)   richieste.Add(OperazioneRichiesta.BackupLocale);
        if (imp.ReqBackupSpeciale) richieste.Add(OperazioneRichiesta.BackupSpeciale);
        if (imp.ReqLogCliente)     richieste.Add(OperazioneRichiesta.LogCliente);
        if (imp.ReqAnomalie)       richieste.Add(OperazioneRichiesta.Anomalie);
        if (imp.ReqDiscoServizio)  richieste.Add(OperazioneRichiesta.DiscoServizio);

        await audit.LogAsync("API_CALL", $"Heartbeat impianto {impId} ({richieste.Count} richieste pending)");

        return Ok(new HeartbeatResponse(
            ImpiantoId: imp.Id,
            ServerUtc: now.Now,
            Bloccato: imp.Bloccato,
            MotivoBlocco: imp.MotivoBlocco,
            RichiesteAttive: richieste,
            LdkAggiornato: null,
            RicettaJson: imp.RicettaJson));
    }

    public record AckRequest(bool Successo, string? Dettaglio, string? PayloadJson);

    /// <summary>POST /api/v1/heartbeat/ack/{op} — l'impianto conferma l'esecuzione di una richiesta.</summary>
    [HttpPost("ack/{op:int}")]
    public async Task<IActionResult> Ack(int op, [FromBody] AckRequest req)
    {
        var impId = User.FindFirst("impiantoId")?.Value;
        if (string.IsNullOrEmpty(impId)) return Unauthorized();
        var imp = await db.Impianti.FindAsync(impId);
        if (imp is null) return NotFound();

        var enumOp = (OperazioneRichiesta)op;
        var dettaglio = req?.Dettaglio ?? "";
        var ok = req?.Successo ?? false;

        switch (enumOp)
        {
            case OperazioneRichiesta.LdkUpdate:
                await audit.LogAsync("API_CALL", $"Impianto {impId}: LDK update {(ok ? "OK" : "FAIL")} ({dettaglio})");
                break;
            case OperazioneRichiesta.ConfigUpdate:
                await audit.LogAsync("API_CALL", $"Impianto {impId}: config update {(ok ? "OK" : "FAIL")} ({dettaglio})");
                break;
            case OperazioneRichiesta.BackupLocale:
                imp.ReqBackupLocale = false; // one-shot consumato
                if (ok) imp.UltimoBackupLocaleConfermato = DateTime.UtcNow;
                db.Backup.Add(new BackupRecord
                {
                    ImpiantoId = impId, Data = DateTime.UtcNow,
                    Esito = ok ? "ok" : "errore",
                    Dimensione = req?.PayloadJson?.Length is int x ? $"{x / 1024}KB" : "",
                    Durata = "—",
                });
                await audit.LogAsync("BACKUP_REQ", $"Impianto {impId}: backup locale {(ok ? "OK" : "FAIL")}");
                break;
            case OperazioneRichiesta.BackupSpeciale:
                imp.ReqBackupSpeciale = false;
                await audit.LogAsync("BACKUP_REQ", $"Impianto {impId}: backup speciale {(ok ? "OK" : "FAIL")}");
                break;
            case OperazioneRichiesta.LogCliente:
                imp.ReqLogCliente = false;
                await audit.LogAsync("API_CALL", $"Impianto {impId}: log inviato {(ok ? "OK" : "FAIL")}");
                break;
            case OperazioneRichiesta.Anomalie:
                imp.ReqAnomalie = false;
                if (ok && !string.IsNullOrEmpty(req?.PayloadJson))
                {
                    // payload può portare elenco anomalie da registrare
                    await anomalie.AddAsync(new Anomalia
                    {
                        ImpiantoId = impId, Ts = DateTime.UtcNow,
                        Codice = "RUNTIME", Origine = "ebatch", Livello = "warn",
                        Descrizione = req.PayloadJson.Length > 280 ? req.PayloadJson[..280] : req.PayloadJson,
                    });
                }
                await audit.LogAsync("API_CALL", $"Impianto {impId}: anomalie inviate {(ok ? "OK" : "FAIL")}");
                break;
            case OperazioneRichiesta.DiscoServizio:
                imp.ReqDiscoServizio = false;
                await audit.LogAsync("BACKUP_REQ", $"Impianto {impId}: disco di servizio {(ok ? "OK" : "FAIL")}");
                break;
            default:
                return BadRequest(new { error = "unknown_op" });
        }
        await db.SaveChangesAsync();
        return Ok();
    }
}
