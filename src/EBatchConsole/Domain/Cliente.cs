using System.ComponentModel.DataAnnotations;

namespace EBatchConsole.Domain;

/// <summary>
/// Anagrafica cliente. Codice univoco, ragione sociale, area geografica
/// (italiana/europea/extraeuropea) e provincia (IT) — come da spec PDF "Lista viste".
/// </summary>
public class Cliente
{
    [Key, MaxLength(8)]
    public string Id { get; set; } = "";

    /// <summary>Codice cliente esposto in anagrafica (alias Id, mantenuto per compat con Nav).</summary>
    [MaxLength(20)] public string Codice { get; set; } = "";

    [MaxLength(200)] public string RagSoc { get; set; } = "";
    [MaxLength(120)] public string Citta { get; set; } = "";

    /// <summary>Sigla provincia ISO (es. MO, BS). Vuota per clienti non italiani.</summary>
    [MaxLength(4)]   public string Provincia { get; set; } = "";

    /// <summary>Italiana | Europea | ExtraEuropea — usata da Nav per fatturazione.</summary>
    [MaxLength(20)]  public string AreaGeografica { get; set; } = "Italiana";

    [MaxLength(20)]  public string Piva { get; set; } = "";
    [MaxLength(20)]  public string CodiceFiscale { get; set; } = "";
    [MaxLength(120)] public string Referente { get; set; } = "";
    [MaxLength(160)] public string Email { get; set; } = "";
    [MaxLength(40)]  public string Tel { get; set; } = "";
    [MaxLength(120)] public string Settore { get; set; } = "";
    public DateOnly ClienteDal { get; set; }

    /// <summary>
    /// Cliente bloccato a livello operativo generale: niente offerte, niente nuove
    /// commesse, niente spedizioni materiale (PDF Riunione 2026-05-07 §4).
    /// Un cliente bloccato fa rifiutare anche il login API dei suoi impianti.
    /// </summary>
    public bool Bloccato { get; set; }
    [MaxLength(280)] public string? MotivoBlocco { get; set; }

    /// <summary>
    /// Blocco assistenza: distinto dal blocco generale (riunione 2026-05-07: "qua
    /// suddividevano il blocco del cliente e il blocco dell'assistenza").
    /// Un cliente con assistenza pagata può essere bloccato sull'assistenza per altre
    /// commesse insolute, e viceversa.
    /// </summary>
    public bool BloccatoAssistenza { get; set; }
    [MaxLength(280)] public string? MotivoBloccoAssistenza { get; set; }

    /// <summary>
    /// Livello di escalation corrente del cliente, cumulativo dei solleciti aperti.
    /// 0 = nessun sollecito aperto. 1-5 = come <see cref="Sollecito.LivelloEscalation"/>.
    /// </summary>
    public int LivelloEscalationCorrente { get; set; }

    public List<Impianto> Impianti { get; set; } = new();
    public List<Licenza> Licenze { get; set; } = new();
}
