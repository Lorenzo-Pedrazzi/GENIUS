using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EBatchConsole.Domain;

/// <summary>
/// Impianto installato presso il cliente. Può avere LDK (se EBATCH) o esserne privo
/// (impianti pre-EBATCH gestiti solo a contratto manutenzione).
/// Gli impianti tracciano:
///   • timestamp dell'ultimo cambio di stato online/offline
///   • flag one-shot per backup locale, backup speciale, disco di servizio,
///     richiesta log e richiesta anomalie (consumati al prossimo heartbeat)
///   • flag bloccato (per condizioni di blocco utente da definire)
/// </summary>
public class Impianto
{
    [Key, MaxLength(8)]
    public string Id { get; set; } = "";

    [MaxLength(8)] public string ClienteId { get; set; } = "";
    [ForeignKey(nameof(ClienteId))]
    public Cliente? Cliente { get; set; }

    [MaxLength(120)] public string Nome { get; set; } = "";

    /// <summary>Vuoto per impianti senza EBATCH (es. solo manutenzione hardware).</summary>
    [MaxLength(40)]  public string? Ldk { get; set; }

    [MaxLength(80)]  public string PlcTipo { get; set; } = "";
    [MaxLength(20)]  public string PlcVer { get; set; } = "";
    [MaxLength(40)]  public string PlcHwVersion { get; set; } = "";
    [MaxLength(20)]  public string EbatchVer { get; set; } = "";

    public bool Online { get; set; }
    public int? HeartbeatSec { get; set; }

    /// <summary>Timestamp del passaggio a online corrente (null se mai stato online).</summary>
    public DateTime? OnlineDa { get; set; }
    /// <summary>Timestamp del passaggio a offline corrente (null se attualmente online).</summary>
    public DateTime? OfflineDa { get; set; }

    [MaxLength(40)] public string IpAddress { get; set; } = "";
    public DateOnly Installato { get; set; }
    public DateTime UltimoBackup { get; set; }
    public bool BackupOk { get; set; }
    public DateTime? UltimoBackupLocaleConfermato { get; set; }
    public int OreAssistenzaTot { get; set; }

    // ── Richieste one-shot consumate al prossimo heartbeat (cfr. PDF "Api"). ──
    public bool ReqBackupLocale { get; set; }
    public bool ReqBackupSpeciale { get; set; }
    public bool ReqDiscoServizio { get; set; }
    public bool ReqLogCliente { get; set; }
    public bool ReqAnomalie { get; set; }

    /// <summary>true → l'impianto è bloccato (es. licenza ceduta, scaduta non rinnovata, anomalia bloccante).</summary>
    public bool Bloccato { get; set; }
    [MaxLength(200)] public string? MotivoBlocco { get; set; }

    /// <summary>Configurazione (ricetta) JSON dell'impianto, sincronizzata via heartbeat.</summary>
    [Column(TypeName = "jsonb")]
    public string? RicettaJson { get; set; }
}
