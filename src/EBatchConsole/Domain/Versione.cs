using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EBatchConsole.Domain;

public class VersioneRelease
{
    public int Id { get; set; }

    [MaxLength(8)] public string ImpiantoId { get; set; } = "";
    [ForeignKey(nameof(ImpiantoId))]
    public Impianto? Impianto { get; set; }

    /// <summary>plc | eb</summary>
    [MaxLength(8)] public string Kind { get; set; } = "";

    [MaxLength(20)] public string Versione { get; set; } = "";
    public DateOnly Data { get; set; }
    [MaxLength(120)] public string Note { get; set; } = "";
}

public class BackupRecord
{
    public int Id { get; set; }

    [MaxLength(8)] public string ImpiantoId { get; set; } = "";
    [ForeignKey(nameof(ImpiantoId))]
    public Impianto? Impianto { get; set; }

    public DateTime Data { get; set; }
    [MaxLength(20)] public string Esito { get; set; } = "";
    [MaxLength(20)] public string Dimensione { get; set; } = "";
    [MaxLength(20)] public string Durata { get; set; } = "";
}

public class Assistenza
{
    public int Id { get; set; }

    [MaxLength(8)] public string ImpiantoId { get; set; } = "";
    [ForeignKey(nameof(ImpiantoId))]
    public Impianto? Impianto { get; set; }

    public DateOnly Data { get; set; }
    [MaxLength(60)] public string Tecnico { get; set; } = "";
    [MaxLength(120)] public string Titolo { get; set; } = "";
    public int Ore { get; set; }
    [MaxLength(20)] public string Tipo { get; set; } = "";
}

public class Sollecito
{
    public int Id { get; set; }

    [MaxLength(8)] public string ImpiantoId { get; set; } = "";
    [MaxLength(8)] public string ContrattoSlug { get; set; } = "";
    [MaxLength(8)] public string ClienteId { get; set; } = "";

    public DateOnly Data { get; set; }
    [MaxLength(160)] public string Oggetto { get; set; } = "";
    [MaxLength(160)] public string Mittente { get; set; } = "";
    [MaxLength(20)]  public string Stato { get; set; } = "";

    /// <summary>
    /// Livello di escalation del sollecito (PDF Riunione 2026-05-07 §4):
    ///   1 = giallo bianco (primo sollecito gentile)
    ///   2 = giallo arancio (sollecito formale)
    ///   3 = giallo azzurro (ultimo avviso)
    ///   4 = rosso (cliente bloccato, AD informato)
    ///   5 = nero (AD coinvolto direttamente; sblocco con tangente)
    /// </summary>
    public int LivelloEscalation { get; set; } = 1;

    /// <summary>Causale: "scadenza_contratto" | "fattura_insoluta" | "riba_insoluta".</summary>
    [MaxLength(40)] public string Causale { get; set; } = "scadenza_contratto";

    /// <summary>Importo eventualmente dovuto al sollecito (info amministrativa).</summary>
    public decimal? ImportoDovuto { get; set; }

    /// <summary>Tangente concordata per sblocco al livello "nero" (penale).</summary>
    public decimal? TangenteSblocco { get; set; }

    /// <summary>Vero se al livello rosso/nero scatta il blocco operativo del cliente.</summary>
    public bool BloccoAttivato { get; set; }

    /// <summary>Note libere amministrative (chi ha gestito, esiti telefonate, ecc.).</summary>
    [MaxLength(500)] public string? Note { get; set; }
}

public class FileAllegato
{
    public int Id { get; set; }

    [MaxLength(8)] public string ImpiantoId { get; set; } = "";
    [ForeignKey(nameof(ImpiantoId))]
    public Impianto? Impianto { get; set; }

    [MaxLength(160)] public string Nome { get; set; } = "";
    [MaxLength(10)]  public string Tipo { get; set; } = "";
    [MaxLength(20)]  public string Size { get; set; } = "";
    public long SizeBytes { get; set; }
    public DateOnly Data { get; set; }
    public bool IsNew { get; set; }

    [MaxLength(120)] public string CaricatoDa { get; set; } = "";

    /// <summary>Contenuto binario del file (bytea Postgres). Null per i seed mock.</summary>
    public byte[]? Contenuto { get; set; }
}
