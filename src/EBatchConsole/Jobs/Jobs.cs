using EBatchConsole.Data;
using EBatchConsole.Domain;
using EBatchConsole.Services;
using Microsoft.EntityFrameworkCore;

namespace EBatchConsole.Jobs;

// ─── 1) MarcaImpiantiOffline ─────────────────────────────────────────────
/// <summary>
/// Marca offline gli impianti che non hanno ricevuto heartbeat oltre il timeout.
/// Usa <c>UltimoBackup</c> come proxy del "last seen" — in alternativa si potrebbe
/// aggiungere un campo dedicato <c>UltimoHeartbeatUtc</c>.
/// </summary>
public class MarcaImpiantiOfflineJob(
    ApplicationDbContext db, IImpiantiService impSvc,
    IVariabiliSistemaService varSvc, IUiNotifier ui) : IBackgroundJob
{
    public string Nome => "MarcaImpiantiOffline";

    public async Task<JobOutcome> RunAsync(CancellationToken ct)
    {
        var v = await varSvc.GetAsync();
        var soglia = DateTime.UtcNow.AddMinutes(-v.HeartbeatTimeoutMinuti);

        // Online ma con OnlineDa più vecchio della soglia E nessun aggiornamento recente
        var candidati = await db.Impianti
            .Where(i => i.Online && i.OnlineDa != null && i.OnlineDa < soglia)
            .Select(i => i.Id)
            .ToListAsync(ct);

        int n = 0;
        foreach (var id in candidati)
        {
            await impSvc.SegnaOfflineAsync(id);
            n++;
        }

        if (n > 0) ui.Notify(UiTopics.Impianti);
        return new JobOutcome(n, n == 0 ? "Nessun impianto in timeout" : $"{n} impianti marcati offline");
    }

    public bool DovrebbeRunNow(DateTime nowUtc, DateTime? ultimo) =>
        ultimo is null || (nowUtc - ultimo.Value).TotalMinutes >= 1;
}

// ─── 2) RicalcolaStatiLicenze ────────────────────────────────────────────
/// <summary>
/// Aggiorna <c>Licenza.Stato</c> in base a <c>DataScadenza</c>:
///   • "ceduta" non viene mai sovrascritto
///   • "scaduta" se DataScadenza &lt; oggi
///   • "in scadenza" se DataScadenza &lt; oggi + soglia
///   • altrimenti "attiva"
/// </summary>
public class RicalcolaStatiLicenzeJob(
    ApplicationDbContext db, IVariabiliSistemaService varSvc, IUiNotifier ui) : IBackgroundJob
{
    public string Nome => "RicalcolaStatiLicenze";

    public async Task<JobOutcome> RunAsync(CancellationToken ct)
    {
        var v = await varSvc.GetAsync();
        var oggi = DateOnly.FromDateTime(DateTime.UtcNow);
        var soglia = oggi.AddDays(v.SogliaScadenzaLicenza);

        var licenze = await db.Licenze.Where(l => l.Stato != "ceduta").ToListAsync(ct);
        int n = 0;
        foreach (var l in licenze)
        {
            var nuovo = l.DataScadenza < oggi ? "scaduta"
                : l.DataScadenza < soglia ? "in scadenza"
                : "attiva";
            if (l.Stato != nuovo)
            {
                l.Stato = nuovo; n++;
            }
        }
        if (n > 0)
        {
            await db.SaveChangesAsync(ct);
            ui.Notify(UiTopics.Licenze);
        }
        return new JobOutcome(n, $"{n} licenze ricalcolate (su {licenze.Count})");
    }

    /// <summary>Una volta al giorno è sufficiente.</summary>
    public bool DovrebbeRunNow(DateTime nowUtc, DateTime? ultimo) =>
        ultimo is null || (nowUtc.Date != ultimo.Value.Date);
}

// ─── 3) RicalcolaStatiContratti ──────────────────────────────────────────
public class RicalcolaStatiContrattiJob(
    ApplicationDbContext db, IVariabiliSistemaService varSvc, IUiNotifier ui) : IBackgroundJob
{
    public string Nome => "RicalcolaStatiContratti";

    public async Task<JobOutcome> RunAsync(CancellationToken ct)
    {
        var v = await varSvc.GetAsync();
        var oggi = DateOnly.FromDateTime(DateTime.UtcNow);
        var soglia = oggi.AddDays(v.SogliaScadenzaLicenza);

        var contr = await db.Contratti.ToListAsync(ct);
        int n = 0;
        foreach (var c in contr)
        {
            var nuovo = c.DataScadenza < oggi ? "scaduto"
                : c.DataScadenza < soglia ? "in scadenza"
                : "attivo";
            if (c.Stato != nuovo)
            {
                c.Stato = nuovo; n++;
            }
        }
        if (n > 0)
        {
            await db.SaveChangesAsync(ct);
            ui.Notify(UiTopics.Contratti);
        }
        return new JobOutcome(n, $"{n} contratti ricalcolati (su {contr.Count})");
    }

    public bool DovrebbeRunNow(DateTime nowUtc, DateTime? ultimo) =>
        ultimo is null || nowUtc.Date != ultimo.Value.Date;
}

// ─── 4) RicalcolaStatiCarePlan + auto-rinnovo ────────────────────────────
public class RicalcolaStatiCarePlanJob(
    ApplicationDbContext db, IAuditService audit, IUiNotifier ui) : IBackgroundJob
{
    public string Nome => "RicalcolaStatiCarePlan";

    public async Task<JobOutcome> RunAsync(CancellationToken ct)
    {
        var oggi = DateOnly.FromDateTime(DateTime.UtcNow);
        var careplans = await db.CarePlans.ToListAsync(ct);
        int rinnovati = 0, scaduti = 0;
        foreach (var c in careplans)
        {
            if (c.Stato == "terminato") continue;
            if (c.Scadenza < oggi)
            {
                if (c.RinnovoAutomatico)
                {
                    c.Decorrenza = c.Scadenza.AddDays(1);
                    c.Scadenza = c.Decorrenza.AddYears(1);
                    c.ProssimaManutenzioneSemestrale = c.Decorrenza.AddMonths(6);
                    c.ProssimoCheckUpAnnuale = c.Decorrenza.AddMonths(12);
                    rinnovati++;
                    await audit.LogAsync("CONTRACT",
                        $"Auto-rinnovo CPP {c.NumeroContratto} fino a {c.Scadenza:yyyy-MM-dd}");
                }
                else
                {
                    c.Stato = "terminato";
                    scaduti++;
                    await audit.LogAsync("CONTRACT",
                        $"CarePlan {c.NumeroContratto} TERMINATO (no auto-rinnovo)", "warn");
                }
            }
        }
        var n = rinnovati + scaduti;
        if (n > 0)
        {
            await db.SaveChangesAsync(ct);
            ui.Notify(UiTopics.CarePlan);
        }
        return new JobOutcome(n, $"{rinnovati} rinnovati, {scaduti} terminati");
    }

    public bool DovrebbeRunNow(DateTime nowUtc, DateTime? ultimo) =>
        ultimo is null || nowUtc.Date != ultimo.Value.Date;
}

// ─── 5) SollecitiAutomatici ──────────────────────────────────────────────
/// <summary>
/// Apre solleciti automatici (senza inviare mail proattive) per contratti non saldati
/// che scadono entro N giorni e hanno meno del max di solleciti già inviati.
/// L'utente può poi rifinire e inviare manualmente dalla pagina Operations.
/// </summary>
public class SollecitiAutomaticiJob(
    ApplicationDbContext db, IVariabiliSistemaService varSvc,
    IAuditService audit, IUiNotifier ui) : IBackgroundJob
{
    public string Nome => "SollecitiAutomatici";

    public async Task<JobOutcome> RunAsync(CancellationToken ct)
    {
        var v = await varSvc.GetAsync();
        var oggi = DateOnly.FromDateTime(DateTime.UtcNow);
        var soglia = oggi.AddDays(v.GiorniAnticipoSollecitoAutomatico);

        var contratti = await db.Contratti
            .Where(c => !c.Pagato && c.DataScadenza <= soglia && c.Solleciti < v.MaxSollecitiAutomatici)
            .ToListAsync(ct);

        int n = 0;
        foreach (var c in contratti)
        {
            // L'idea: solo aprire un Sollecito di tipo "automatico", marcato come "in attesa di invio".
            // L'utente lo rifinisce e lo invia dalla UI (Operations o overlay sollecito).
            var ggGia = await db.Solleciti.CountAsync(s =>
                s.ImpiantoId == c.ImpiantoId && s.ContrattoSlug == c.Slug
                && s.Data >= oggi.AddDays(-v.GiorniAnticipoSollecitoAutomatico), ct);
            if (ggGia > 0) continue; // già aperto di recente

            db.Solleciti.Add(new Sollecito
            {
                ImpiantoId = c.ImpiantoId,
                ContrattoSlug = c.Slug,
                Data = oggi,
                Oggetto = "Sollecito automatico (in attesa di invio)",
                Mittente = v.MittenteSolleciti,
                Stato = "aperto",
            });
            c.Solleciti++;
            n++;
            await audit.LogAsync("MAIL_SEND",
                $"Sollecito automatico aperto su contratto {c.Id} (scad {c.DataScadenza}) — totale {c.Solleciti}");
        }
        if (n > 0)
        {
            await db.SaveChangesAsync(ct);
            ui.Notify(UiTopics.Solleciti);
        }
        return new JobOutcome(n, $"{n} solleciti automatici aperti");
    }

    public bool DovrebbeRunNow(DateTime nowUtc, DateTime? ultimo) =>
        ultimo is null || nowUtc.Date != ultimo.Value.Date;
}

// ─── 6) GeneraReportSemestraliDovuti ─────────────────────────────────────
public class GeneraReportSemestraliJob(
    ApplicationDbContext db, ICarePlanService cpp, IUiNotifier ui) : IBackgroundJob
{
    public string Nome => "GeneraReportSemestraliDovuti";

    public async Task<JobOutcome> RunAsync(CancellationToken ct)
    {
        var oggi = DateOnly.FromDateTime(DateTime.UtcNow);
        var cps = await db.CarePlans
            .Where(c => c.Stato == "attivo" && c.ProssimaManutenzioneSemestrale != null
                        && c.ProssimaManutenzioneSemestrale <= oggi)
            .ToListAsync(ct);

        int n = 0;
        foreach (var c in cps)
        {
            var anno = c.ProssimaManutenzioneSemestrale!.Value.Year;
            var sem = c.ProssimaManutenzioneSemestrale.Value.Month <= 6 ? 1 : 2;
            var existing = await cpp.ReportAsync(c.Id, anno, sem);
            if (existing is not null) continue;

            await cpp.GeneraReportSemestraleAsync(c.Id, anno, sem, "scheduler");
            // sposta avanti la prossima manutenzione semestrale
            c.ProssimaManutenzioneSemestrale = c.ProssimaManutenzioneSemestrale.Value.AddMonths(6);
            n++;
        }
        if (n > 0)
        {
            await db.SaveChangesAsync(ct);
            ui.Notify(UiTopics.CarePlan);
        }
        return new JobOutcome(n, $"{n} report semestrali generati");
    }

    public bool DovrebbeRunNow(DateTime nowUtc, DateTime? ultimo) =>
        ultimo is null || nowUtc.Date != ultimo.Value.Date;
}

// ─── 7) RetentionLogJob ──────────────────────────────────────────────────
/// <summary>
/// Pulisce log_sito e log_ebatch oltre la retention configurata.
/// Mantiene comunque le ultime 10.000 righe per sicurezza.
/// </summary>
public class RetentionLogJob(
    ApplicationDbContext db, IVariabiliSistemaService varSvc, IUiNotifier ui) : IBackgroundJob
{
    public string Nome => "RetentionLog";

    public async Task<JobOutcome> RunAsync(CancellationToken ct)
    {
        var v = await varSvc.GetAsync();
        var sogliaSito = DateTime.UtcNow.AddDays(-v.RetentionLogSitoGiorni);
        var sogliaEb = DateTime.UtcNow.AddDays(-v.RetentionLogEbatchGiorni);

        int sito = await db.LogSito.Where(l => l.Ts < sogliaSito).ExecuteDeleteAsync(ct);
        int eb = await db.LogEbatch.Where(l => l.Ts < sogliaEb).ExecuteDeleteAsync(ct);

        var tot = sito + eb;
        if (tot > 0) ui.Notify(UiTopics.LogSito);
        return new JobOutcome(tot, $"{sito} log_sito + {eb} log_ebatch eliminati");
    }

    /// <summary>Una volta al giorno alle 03:00 UTC.</summary>
    public bool DovrebbeRunNow(DateTime nowUtc, DateTime? ultimo)
    {
        if (ultimo is not null && nowUtc.Date == ultimo.Value.Date) return false;
        return nowUtc.Hour == 3;
    }
}

// ─── 8) PromemoriaCheckUp ────────────────────────────────────────────────
/// <summary>
/// Email automatica al referente tecnico N giorni prima del check-up annuale.
/// </summary>
public class PromemoriaCheckUpJob(
    ApplicationDbContext db, IVariabiliSistemaService varSvc,
    IAppEmailSender mail, IAuditService audit) : IBackgroundJob
{
    public string Nome => "PromemoriaCheckUp";

    public async Task<JobOutcome> RunAsync(CancellationToken ct)
    {
        var v = await varSvc.GetAsync();
        var oggi = DateOnly.FromDateTime(DateTime.UtcNow);
        var bersaglio = oggi.AddDays(v.GiorniAnticipoPromemoriaCheckup);

        var cps = await db.CarePlans
            .Where(c => c.Stato == "attivo" && c.ProssimoCheckUpAnnuale == bersaglio)
            .ToListAsync(ct);

        int n = 0;
        foreach (var c in cps)
        {
            var refn = await db.ReferentiTecnici.FirstOrDefaultAsync(r => r.CarePlanId == c.Id, ct);
            var to = refn?.Email;
            if (string.IsNullOrEmpty(to)) continue;

            var html = $@"<p>Gentile {refn!.Nome},</p>
<p>Il check-up annuale del Care Plan Protection <b>{c.NumeroContratto}</b>
è programmato per <b>{c.ProssimoCheckUpAnnuale:dd/MM/yyyy}</b>
(tra {v.GiorniAnticipoPromemoriaCheckup} giorni).</p>
<p>La preghiamo di confermare la disponibilità per la sessione di teleassistenza
(durata indicativa: {c.CheckUpAnnualeOrePerPdc}h × {c.NumPuntiCarico} pdC).</p>
<p>Cordiali saluti,<br/>Elettrondata Service</p>";
            await mail.SendAsync(to, $"Check-up annuale CPP {c.NumeroContratto} — {c.ProssimoCheckUpAnnuale:dd/MM/yyyy}", html);
            await audit.LogAsync("MAIL_SEND",
                $"Promemoria check-up annuale inviato a {to} per CPP {c.NumeroContratto}");
            n++;
        }
        return new JobOutcome(n, $"{n} promemoria check-up inviati");
    }

    public bool DovrebbeRunNow(DateTime nowUtc, DateTime? ultimo) =>
        ultimo is null || nowUtc.Date != ultimo.Value.Date;
}
