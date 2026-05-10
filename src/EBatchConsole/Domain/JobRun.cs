using System.ComponentModel.DataAnnotations;

namespace EBatchConsole.Domain;

/// <summary>
/// Esecuzione di un job schedulato. Una riga per ogni run di ogni job.
/// </summary>
public class JobRun
{
    public int Id { get; set; }

    [MaxLength(60)] public string JobNome { get; set; } = "";
    public DateTime InizioUtc { get; set; }
    public DateTime FineUtc { get; set; }
    public int DurataMs { get; set; }

    /// <summary>Numero entità modificate dal job (per leggibilità).</summary>
    public int Modifiche { get; set; }

    /// <summary>"ok" | "errore" | "saltato"</summary>
    [MaxLength(20)] public string Esito { get; set; } = "ok";

    [MaxLength(500)] public string? Riepilogo { get; set; }
    [MaxLength(2000)] public string? Errore { get; set; }
}
