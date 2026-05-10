using System.ComponentModel.DataAnnotations;

namespace EBatchConsole.Domain;

/// <summary>
/// Configurazione globale dell'applicazione. Singleton (sempre Id = 1).
/// Pagina di amministrazione per modificare retention, intervalli, soglie.
/// </summary>
public class VariabiliSistema
{
    [Key]
    public int Id { get; set; } = 1;

    /// <summary>Intervallo (minuti) tra heartbeat attesi: usato per marcare offline.</summary>
    public int HeartbeatTimeoutMinuti { get; set; } = 5;

    /// <summary>Giorni di retention per LogSito.</summary>
    public int RetentionLogSitoGiorni { get; set; } = 365;
    public int RetentionLogEbatchGiorni { get; set; } = 90;

    /// <summary>Frequenza richiesta backup speciale (giorni).</summary>
    public int BackupSpecialeFrequenzaGiorni { get; set; } = 30;

    /// <summary>Soglia in giorni sotto cui una licenza viene marcata "in scadenza".</summary>
    public int SogliaScadenzaLicenza { get; set; } = 90;

    /// <summary>Email mittente per i solleciti automatici.</summary>
    [MaxLength(160)] public string MittenteSolleciti { get; set; } = "amministrazione@elettrondata.it";

    /// <summary>Email Cc default per i solleciti.</summary>
    [MaxLength(160)] public string CcSolleciti { get; set; } = "";

    /// <summary>Pre-avviso disdetta CPP in giorni (default contratto Pippo: 60).</summary>
    public int PreavvisoDisdettaCppGiorni { get; set; } = 60;

    // ── Configurazione scheduler job ──
    public bool SchedulerAbilitato { get; set; } = true;
    /// <summary>Intervallo (minuti) di esecuzione del scheduler. Default 1 minuto.</summary>
    public int SchedulerIntervalloMinuti { get; set; } = 1;

    /// <summary>Giorni di anticipo per aprire un sollecito automatico su contratto non saldato in scadenza.</summary>
    public int GiorniAnticipoSollecitoAutomatico { get; set; } = 7;

    /// <summary>Giorni di anticipo per inviare un promemoria email del check-up annuale CPP.</summary>
    public int GiorniAnticipoPromemoriaCheckup { get; set; } = 14;

    /// <summary>Numero massimo di solleciti automatici per contratto (poi richiede intervento manuale).</summary>
    public int MaxSollecitiAutomatici { get; set; } = 3;

    public DateTime ModificatoIl { get; set; } = DateTime.UtcNow;
    [MaxLength(120)] public string ModificatoDa { get; set; } = "system";
}
