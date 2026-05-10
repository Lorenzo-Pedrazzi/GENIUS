using EBatchConsole.Data;
using EBatchConsole.Domain;
using Microsoft.EntityFrameworkCore;

namespace EBatchConsole.Services;

/// <summary>
/// Care Plan Protection — orchestrazione completa contratto Calcestruzzi Pippo v4.
/// Articoli 1-13 + Allegati A/B/C/D/E.
/// </summary>
public interface ICarePlanService
{
    Task<CarePlan?> ByImpiantoAsync(string impiantoId);
    Task<CarePlan?> ByNumeroContrattoAsync(string numero);

    /// <summary>
    /// Attivazione Care Plan: oltre al record CarePlan popola tutte le tabelle di dettaglio
    /// (servizi inclusi, responsabilità opzione, baseline placeholder, checklist 12-step,
    /// referente tecnico, configurazione hardware, configurazione accesso remoto,
    /// protocollo backup autonomo se Opz B/C).
    /// </summary>
    Task<int> AttivaAsync(CarePlan c);
    Task UpdateAsync(CarePlan c);

    Task<List<BaselineParametriPesatura>> BaselineAsync(int carePlanId);
    Task SetBaselineAsync(int carePlanId, IEnumerable<BaselineParametriPesatura> rows);

    Task<List<KpiSemestrale>> KpiAsync(int carePlanId, int? anno = null, int? semestre = null);
    Task GeneraKpiPerPeriodoAsync(int carePlanId, int anno, int semestre);

    Task<List<StoricoInterventoCpp>> StoricoAsync(int carePlanId);
    Task<int> RegistraInterventoAsync(StoricoInterventoCpp s);

    Task<List<ServizioInclusoCpp>> ServiziAsync(int carePlanId);
    Task<List<ResponsabilitaOpzioneCpp>> ResponsabilitaAsync(int carePlanId);

    Task<ReferenteTecnicoImpianto?> ReferenteAsync(int carePlanId);
    Task SetReferenteAsync(ReferenteTecnicoImpianto r);

    Task<ConfigurazioneHardware?> HardwareAsync(int carePlanId);
    Task SetHardwareAsync(ConfigurazioneHardware h);

    Task<ConfigurazioneAccessoRemoto?> AccessoRemotoAsync(int carePlanId);
    Task SetAccessoRemotoAsync(ConfigurazioneAccessoRemoto a);
    Task<List<LogAccessoRemoto>> LogAccessoRemotoAsync(int carePlanId);
    Task RegistraSessioneRemotoAsync(LogAccessoRemoto l);
    Task SospendiSlaAsync(int carePlanId, string motivo);
    Task RipristinaSlaAsync(int carePlanId);

    Task<ProtocolloBackupAutonomo?> ProtocolloBackupAsync(int carePlanId);
    Task SetProtocolloBackupAsync(ProtocolloBackupAutonomo p);
    Task<List<RegistroBackupAutonomo>> RegistroBackupAsync(int carePlanId);
    Task RegistraBackupAutonomoAsync(RegistroBackupAutonomo r);

    Task<List<ChecklistAttivazioneStep>> ChecklistAsync(int carePlanId);
    Task SpuntaStepAsync(int stepId, string tecnico, string? note);

    Task<List<ReportSemestraleCpp>> ReportListAsync(int carePlanId);
    Task<ReportSemestraleCpp?> ReportAsync(int carePlanId, int anno, int semestre);
    Task<int> GeneraReportSemestraleAsync(int carePlanId, int anno, int semestre, string responsabile);

    /// <summary>Verifica se l'impianto è in finestra di sospensione SLA (cfr. Allegato C).</summary>
    Task<bool> SlaSospesoAsync(int carePlanId);
}

public class CarePlanService(ApplicationDbContext db, IAuditService audit) : ICarePlanService
{
    public Task<CarePlan?> ByImpiantoAsync(string impiantoId) =>
        db.CarePlans.AsNoTracking().FirstOrDefaultAsync(c => c.ImpiantoId == impiantoId);

    public Task<CarePlan?> ByNumeroContrattoAsync(string numero) =>
        db.CarePlans.AsNoTracking().FirstOrDefaultAsync(c => c.NumeroContratto == numero);

    public async Task<int> AttivaAsync(CarePlan c)
    {
        c.SlaOre = SlaPerLivello(c.Livello);
        c.OrarioCopertura = c.Livello == "Enterprise"
            ? "Lun-Ven 8:00-18:00 + Sab 8:00-13:00"
            : "Lun-Ven 8:00-18:00";
        c.FrequenzaBackup = c.Livello == "Essential" ? "Mensile" : "Settimanale";
        if (c.Decorrenza == default) c.Decorrenza = DateOnly.FromDateTime(DateTime.UtcNow);
        if (c.Scadenza == default) c.Scadenza = c.Decorrenza.AddYears(1);
        if (c.ProssimaManutenzioneSemestrale is null) c.ProssimaManutenzioneSemestrale = c.Decorrenza.AddMonths(6);
        if (c.ProssimoCheckUpAnnuale is null) c.ProssimoCheckUpAnnuale = c.Decorrenza.AddMonths(12);
        if (string.IsNullOrEmpty(c.NumeroContratto))
            c.NumeroContratto = $"CPP-{c.Decorrenza.Year}-{Random.Shared.Next(1, 9999):D4}";

        // Calcolo canone se non già fissato dall'UI:
        if (c.CanoneAnnuo == 0)
        {
            // base €2665/pdC × moltiplicatore livello × pdC × (1 - sconto/100) × (1 - riduzione opzione/100)
            var moltLiv = c.Livello switch { "Professional" => 1.15m, "Enterprise" => 1.30m, _ => 1.0m };
            c.CanoneListinoOpzA = 2665m * moltLiv * c.NumPuntiCarico;
            var sconto = c.ScontoPercCpp == 0 ? 10m : c.ScontoPercCpp;
            var riduzione = c.RiduzioneCanonePercOpzione;
            c.CanoneAnnuo = decimal.Round(
                c.CanoneListinoOpzA * (1 - sconto / 100m) * (1 - riduzione / 100m), 2);
        }

        db.CarePlans.Add(c);
        await db.SaveChangesAsync();

        // ── Sub-tabelle: servizi inclusi, responsabilità, checklist 12-step ──
        db.ServiziInclusiCpp.AddRange(CppCatalogo.ServiziDiLivello(c.Livello, c.Id));
        db.ResponsabilitaOpzioniCpp.AddRange(CppCatalogo.ResponsabilitaPerOpzione(c.Id, c.Livello));
        db.ChecklistAttivazione.AddRange(CppCatalogo.ChecklistAttivazioneStandard(c.Id));

        // Configurazione hardware vuota (compilabile in seguito)
        db.ConfigurazioniHardware.Add(new ConfigurazioneHardware { CarePlanId = c.Id });
        // Configurazione accesso remoto base
        db.ConfigurazioniAccessoRemoto.Add(new ConfigurazioneAccessoRemoto
        {
            CarePlanId = c.Id,
            DataConfigIniziale = c.Decorrenza,
        });
        // Protocollo backup autonomo se Opzione B o C
        if (c.Opzione == "B" || c.Opzione == "C")
        {
            db.ProtocolliBackupAutonomo.Add(new ProtocolloBackupAutonomo
            {
                CarePlanId = c.Id,
                CopieDaConservare = c.Livello == "Essential" ? 3 : 8,
                FrequenzaMinima = c.Livello == "Essential" ? "Mensile" : "Settimanale",
                ProtocolloAccettato = false,
            });
        }
        // Storico onboarding
        db.StoricoInterventiCpp.Add(new StoricoInterventoCpp
        {
            CarePlanId = c.Id, Data = c.Decorrenza, TipoIntervento = "attivazione",
            Tecnico = c.TecnicoResponsabileAttivazione ?? "Agostino Pio Calasanzio",
            Descrizione = "Onboarding CPP: installazione, configurazione accesso remoto, primo backup, baseline pesatura, formazione operatori.",
            Esito = "Completato", OreImpiegate = 4,
        });
        await db.SaveChangesAsync();

        await audit.LogAsync("CONTRACT",
            $"Attivato CarePlan {c.NumeroContratto} ({c.Livello}/{c.Opzione}) impianto {c.ImpiantoId} — canone €{c.CanoneAnnuo:N2}/anno");
        return c.Id;
    }

    public async Task UpdateAsync(CarePlan c)
    {
        var ex = await db.CarePlans.FindAsync(c.Id);
        if (ex is null) return;
        c.SlaOre = SlaPerLivello(c.Livello);
        db.Entry(ex).CurrentValues.SetValues(c);
        await db.SaveChangesAsync();
        await audit.LogAsync("CONTRACT", $"CarePlan {c.NumeroContratto} aggiornato (liv={c.Livello}, opz={c.Opzione})");
    }

    public Task<List<BaselineParametriPesatura>> BaselineAsync(int carePlanId) =>
        db.Baselines.AsNoTracking().Where(b => b.CarePlanId == carePlanId).ToListAsync();

    public async Task SetBaselineAsync(int carePlanId, IEnumerable<BaselineParametriPesatura> rows)
    {
        var existing = db.Baselines.Where(b => b.CarePlanId == carePlanId);
        db.Baselines.RemoveRange(existing);
        var arr = rows.ToList();
        foreach (var r in arr)
        {
            r.CarePlanId = carePlanId;
            if (r.RilevatoIl == default) r.RilevatoIl = DateOnly.FromDateTime(DateTime.UtcNow);
            db.Baselines.Add(r);
        }
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Baseline pesatura aggiornata per CarePlan {carePlanId} ({arr.Count} righe)");
    }

    public Task<List<KpiSemestrale>> KpiAsync(int carePlanId, int? anno = null, int? semestre = null)
    {
        IQueryable<KpiSemestrale> q = db.KpiSemestrali.AsNoTracking().Where(k => k.CarePlanId == carePlanId);
        if (anno is not null)     q = q.Where(k => k.Anno == anno);
        if (semestre is not null) q = q.Where(k => k.Semestre == semestre);
        return q.OrderByDescending(k => k.Anno).ThenByDescending(k => k.Semestre)
            .ThenBy(k => k.Categoria).ThenBy(k => k.Nome).ToListAsync();
    }

    public async Task GeneraKpiPerPeriodoAsync(int carePlanId, int anno, int semestre)
    {
        var cp = await db.CarePlans.FindAsync(carePlanId);
        if (cp is null) return;

        var existing = db.KpiSemestrali.Where(k => k.CarePlanId == carePlanId && k.Anno == anno && k.Semestre == semestre);
        db.KpiSemestrali.RemoveRange(existing);
        await db.SaveChangesAsync();

        db.KpiSemestrali.AddRange(CppCatalogo.KpiSemestraliPerCarePlan(carePlanId, anno, semestre, cp.Opzione));
        await db.SaveChangesAsync();
        await audit.LogAsync("CREATE", $"Generato set KPI semestrali CP {carePlanId} per {anno}/S{semestre}");
    }

    public Task<List<StoricoInterventoCpp>> StoricoAsync(int carePlanId) =>
        db.StoricoInterventiCpp.AsNoTracking().Where(s => s.CarePlanId == carePlanId)
            .OrderByDescending(s => s.Data).ToListAsync();

    public async Task<int> RegistraInterventoAsync(StoricoInterventoCpp s)
    {
        if (s.Data == default) s.Data = DateOnly.FromDateTime(DateTime.UtcNow);
        db.StoricoInterventiCpp.Add(s);
        await db.SaveChangesAsync();
        await audit.LogAsync("CREATE", $"Intervento CPP '{s.TipoIntervento}' registrato (CP {s.CarePlanId})");
        return s.Id;
    }

    public Task<List<ServizioInclusoCpp>> ServiziAsync(int carePlanId) =>
        db.ServiziInclusiCpp.AsNoTracking().Where(s => s.CarePlanId == carePlanId)
            .OrderBy(s => s.Id).ToListAsync();

    public Task<List<ResponsabilitaOpzioneCpp>> ResponsabilitaAsync(int carePlanId) =>
        db.ResponsabilitaOpzioniCpp.AsNoTracking().Where(r => r.CarePlanId == carePlanId)
            .OrderBy(r => r.Id).ToListAsync();

    public Task<ReferenteTecnicoImpianto?> ReferenteAsync(int carePlanId) =>
        db.ReferentiTecnici.AsNoTracking().FirstOrDefaultAsync(r => r.CarePlanId == carePlanId);

    public async Task SetReferenteAsync(ReferenteTecnicoImpianto r)
    {
        var ex = await db.ReferentiTecnici.FirstOrDefaultAsync(x => x.CarePlanId == r.CarePlanId);
        if (ex is null) db.ReferentiTecnici.Add(r);
        else db.Entry(ex).CurrentValues.SetValues(r);
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Referente tecnico impianto aggiornato (CP {r.CarePlanId})");
    }

    public Task<ConfigurazioneHardware?> HardwareAsync(int carePlanId) =>
        db.ConfigurazioniHardware.AsNoTracking().FirstOrDefaultAsync(h => h.CarePlanId == carePlanId);

    public async Task SetHardwareAsync(ConfigurazioneHardware h)
    {
        var ex = await db.ConfigurazioniHardware.FirstOrDefaultAsync(x => x.CarePlanId == h.CarePlanId);
        if (ex is null) db.ConfigurazioniHardware.Add(h);
        else db.Entry(ex).CurrentValues.SetValues(h);
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Configurazione hardware aggiornata (CP {h.CarePlanId})");
    }

    public Task<ConfigurazioneAccessoRemoto?> AccessoRemotoAsync(int carePlanId) =>
        db.ConfigurazioniAccessoRemoto.AsNoTracking().FirstOrDefaultAsync(a => a.CarePlanId == carePlanId);

    public async Task SetAccessoRemotoAsync(ConfigurazioneAccessoRemoto a)
    {
        var ex = await db.ConfigurazioniAccessoRemoto.FirstOrDefaultAsync(x => x.CarePlanId == a.CarePlanId);
        if (ex is null) db.ConfigurazioniAccessoRemoto.Add(a);
        else db.Entry(ex).CurrentValues.SetValues(a);
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Configurazione accesso remoto aggiornata (CP {a.CarePlanId})");
    }

    public Task<List<LogAccessoRemoto>> LogAccessoRemotoAsync(int carePlanId) =>
        db.LogAccessoRemoto.AsNoTracking().Where(l => l.CarePlanId == carePlanId)
            .OrderByDescending(l => l.Inizio).ToListAsync();

    public async Task RegistraSessioneRemotoAsync(LogAccessoRemoto l)
    {
        if (l.Inizio == default) l.Inizio = DateTime.UtcNow;
        db.LogAccessoRemoto.Add(l);
        await db.SaveChangesAsync();
        await audit.LogAsync("API_CALL",
            $"Sessione accesso remoto CP {l.CarePlanId} da {l.Tecnico} ({l.Strumento}): {l.AttivitaSvolta}");
    }

    public async Task SospendiSlaAsync(int carePlanId, string motivo)
    {
        var a = await db.ConfigurazioniAccessoRemoto.FirstOrDefaultAsync(x => x.CarePlanId == carePlanId);
        if (a is null) return;
        a.Sospeso = true;
        a.MotivoSospensione = motivo;
        a.SospensioneDa = DateTime.UtcNow;
        a.SospensioneA = null;
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"SLA sospesi CP {carePlanId}: {motivo}", "warn");
    }

    public async Task RipristinaSlaAsync(int carePlanId)
    {
        var a = await db.ConfigurazioniAccessoRemoto.FirstOrDefaultAsync(x => x.CarePlanId == carePlanId);
        if (a is null) return;
        a.Sospeso = false;
        a.SospensioneA = DateTime.UtcNow;
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"SLA ripristinati CP {carePlanId}");
    }

    public async Task<bool> SlaSospesoAsync(int carePlanId)
    {
        var a = await db.ConfigurazioniAccessoRemoto.AsNoTracking()
            .FirstOrDefaultAsync(x => x.CarePlanId == carePlanId);
        return a?.Sospeso == true;
    }

    public Task<ProtocolloBackupAutonomo?> ProtocolloBackupAsync(int carePlanId) =>
        db.ProtocolliBackupAutonomo.AsNoTracking().FirstOrDefaultAsync(p => p.CarePlanId == carePlanId);

    public async Task SetProtocolloBackupAsync(ProtocolloBackupAutonomo p)
    {
        var ex = await db.ProtocolliBackupAutonomo.FirstOrDefaultAsync(x => x.CarePlanId == p.CarePlanId);
        if (ex is null) db.ProtocolliBackupAutonomo.Add(p);
        else db.Entry(ex).CurrentValues.SetValues(p);
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Protocollo backup autonomo aggiornato (CP {p.CarePlanId})");
    }

    public Task<List<RegistroBackupAutonomo>> RegistroBackupAsync(int carePlanId) =>
        db.RegistroBackupAutonomo.AsNoTracking().Where(r => r.CarePlanId == carePlanId)
            .OrderByDescending(r => r.DataEsecuzione).ToListAsync();

    public async Task RegistraBackupAutonomoAsync(RegistroBackupAutonomo r)
    {
        if (r.DataEsecuzione == default) r.DataEsecuzione = DateOnly.FromDateTime(DateTime.UtcNow);
        if (string.IsNullOrEmpty(r.NomeFile))
            r.NomeFile = $"eBatch_backup_{r.DataEsecuzione:yyyy-MM-dd}.zip";
        db.RegistroBackupAutonomo.Add(r);
        await db.SaveChangesAsync();
        await audit.LogAsync("BACKUP_REQ",
            $"Backup autonomo registrato CP {r.CarePlanId} {r.DataEsecuzione}: eseguito={r.Eseguito}, integrità={r.IntegritaVerificata}");
    }

    public Task<List<ChecklistAttivazioneStep>> ChecklistAsync(int carePlanId) =>
        db.ChecklistAttivazione.AsNoTracking().Where(s => s.CarePlanId == carePlanId)
            .OrderBy(s => s.Ordine).ToListAsync();

    public async Task SpuntaStepAsync(int stepId, string tecnico, string? note)
    {
        var s = await db.ChecklistAttivazione.FindAsync(stepId);
        if (s is null) return;
        s.Eseguita = true;
        s.DataEsecuzione = DateOnly.FromDateTime(DateTime.UtcNow);
        s.Tecnico = tecnico;
        s.Note = note;
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Checklist attivazione: step {stepId} completato da {tecnico}");
    }

    public Task<List<ReportSemestraleCpp>> ReportListAsync(int carePlanId) =>
        db.ReportSemestraliCpp.AsNoTracking().Where(r => r.CarePlanId == carePlanId)
            .OrderByDescending(r => r.Anno).ThenByDescending(r => r.Semestre).ToListAsync();

    public Task<ReportSemestraleCpp?> ReportAsync(int carePlanId, int anno, int semestre) =>
        db.ReportSemestraliCpp.AsNoTracking()
            .FirstOrDefaultAsync(r => r.CarePlanId == carePlanId && r.Anno == anno && r.Semestre == semestre);

    public async Task<int> GeneraReportSemestraleAsync(int carePlanId, int anno, int semestre, string responsabile)
    {
        var ex = await db.ReportSemestraliCpp.FirstOrDefaultAsync(r => r.CarePlanId == carePlanId && r.Anno == anno && r.Semestre == semestre);
        if (ex is null)
        {
            ex = new ReportSemestraleCpp
            {
                CarePlanId = carePlanId,
                Anno = anno,
                Semestre = semestre,
                DataGenerazione = DateOnly.FromDateTime(DateTime.UtcNow),
                ResponsabileReportistica = responsabile,
                SemaforoStato = "verde",
                CommentoStato = "Stato generale del sistema regolare. Nessuna anomalia critica rilevata.",
                AttivitaEseguite = "1) Manutenzione semestrale parametri pesatura\n2) Verifica celle di carico via software\n3) Monitoraggio remoto\n4) Backup verificati",
                Raccomandazioni = "Mantenere il livello di servizio corrente. Eventuale upgrade a Professional consigliato se aumenta la frequenza di backup richiesta.",
                PianoProssimoSemestre = "Manutenzione semestrale calendarizzata. Check-up annuale entro fine periodo.",
            };
            db.ReportSemestraliCpp.Add(ex);
        }
        else
        {
            ex.DataGenerazione = DateOnly.FromDateTime(DateTime.UtcNow);
            ex.ResponsabileReportistica = responsabile;
        }
        await db.SaveChangesAsync();
        await audit.LogAsync("CREATE", $"Report semestrale generato CP {carePlanId} {anno}/S{semestre} da {responsabile}");
        return ex.Id;
    }

    private static int SlaPerLivello(string livello) => livello switch
    {
        "Essential" => 8,
        "Professional" => 4,
        "Enterprise" => 2,
        _ => 8,
    };
}
