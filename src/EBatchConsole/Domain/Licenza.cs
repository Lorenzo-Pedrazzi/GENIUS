using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EBatchConsole.Domain;

/// <summary>
/// Licenza software EBATCH. Identificata univocamente dall'<b>LDK</b>:
/// stringa costante che è la "discriminante unica del contratto" (cfr. PDF Produzione).
/// </summary>
/// <remarks>
/// Cessione: se l'impianto associato cambia <c>ClienteId</c> o <c>Id</c>, la licenza
/// va invalidata (Stato = "ceduta"). Per detectarlo conserviamo
/// <see cref="ImpiantoSnapshotId"/> + <see cref="ClienteSnapshotId"/> alla creazione.
/// </remarks>
public class Licenza
{
    /// <summary>ID interno (es. "L042"). NON usato come chiave logica → vedi LDK.</summary>
    [Key, MaxLength(8)]
    public string Id { get; set; } = "";

    /// <summary>
    /// LDK — chiave licenza compressa, costante per la vita della licenza.
    /// Formato libero (es. "EBC-XXXX-YYYY-ZZZZ-WWWW"), univoco a DB.
    /// </summary>
    [MaxLength(80), Required]
    public string Ldk { get; set; } = "";

    [MaxLength(8)] public string ClienteId { get; set; } = "";
    [ForeignKey(nameof(ClienteId))]
    public Cliente? Cliente { get; set; }

    [MaxLength(60)]  public string Tipo { get; set; } = "";
    [MaxLength(220)] public string Copertura { get; set; } = "";

    /// <summary>CSV degli IDs impianti coperti.</summary>
    [MaxLength(500)] public string ImpiantiCsv { get; set; } = "";

    [NotMapped]
    public string[] Impianti
    {
        get => string.IsNullOrEmpty(ImpiantiCsv) ? Array.Empty<string>() : ImpiantiCsv.Split(',', StringSplitOptions.RemoveEmptyEntries);
        set => ImpiantiCsv = string.Join(",", value ?? Array.Empty<string>());
    }

    /// <summary>CSV moduli inclusi.</summary>
    [MaxLength(300)] public string ModuliCsv { get; set; } = "";

    [NotMapped]
    public string[] Moduli
    {
        get => string.IsNullOrEmpty(ModuliCsv) ? Array.Empty<string>() : ModuliCsv.Split(',', StringSplitOptions.RemoveEmptyEntries);
        set => ModuliCsv = string.Join(",", value ?? Array.Empty<string>());
    }

    public int Seats { get; set; }
    public decimal Prezzo { get; set; }

    /// <summary>"pagato" | "non pagato" — come da spec Modelli PDF.</summary>
    [MaxLength(20)] public string StatoPagamento { get; set; } = "non pagato";

    [NotMapped]
    public bool Pagato
    {
        get => StatoPagamento == "pagato";
        set => StatoPagamento = value ? "pagato" : "non pagato";
    }

    public DateOnly DataAttivazione { get; set; }
    public DateOnly DataScadenza { get; set; }

    /// <summary>attiva | in scadenza | scaduta | sospesa | ceduta (post-cessione)</summary>
    [MaxLength(20)] public string Stato { get; set; } = "attiva";

    /// <summary>n° solleciti inviati (cfr. spec Modelli PDF: int SOLLECITATO).</summary>
    public int Sollecitato { get; set; }

    [NotMapped]
    public int Solleciti { get => Sollecitato; set => Sollecitato = value; }

    /// <summary>Configurazione/ricetta dell'impianto associata alla licenza (jsonb).</summary>
    [Column(TypeName = "jsonb")]
    public string? RicettaJson { get; set; }

    // ── Stato collaudo (workflow API: Login → InizioCollaudo → AttivazioneLicenza/FineCollaudo) ──
    public DateTime? InizioCollaudoUtc { get; set; }
    public DateTime? FineCollaudoUtc { get; set; }
    public bool CollaudoCompletato { get; set; }

    // ── Detection cessione ──
    /// <summary>Snapshot dell'impianto al momento della creazione/attivazione: se cambia → cessione.</summary>
    [MaxLength(8)]  public string? ImpiantoSnapshotId { get; set; }
    [MaxLength(8)]  public string? ClienteSnapshotId { get; set; }

    // ── Tracciamento sessione API (PDF Api: 409 sessione attiva) ──
    /// <summary>JTI dell'ultimo token JWT emesso. Se non null e <see cref="SessioneScadeIl"/> futuro → sessione attiva.</summary>
    [MaxLength(60)] public string? SessioneAttivaJti { get; set; }
    public DateTime? SessioneScadeIl { get; set; }
    public DateTime? SessioneInizioUtc { get; set; }
}
