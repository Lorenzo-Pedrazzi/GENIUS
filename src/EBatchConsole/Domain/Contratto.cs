using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EBatchConsole.Domain;

/// <summary>
/// Contratto associato a un impianto. <see cref="TipoCanonico"/> è la causale figlia
/// di "Servizi" (riunione 2026-05-07 §3):
///   <c>licenza</c>
/// | <c>assistenza</c>
/// | <c>manutenzione</c>
/// | <c>careplan</c>
/// | <c>canoni_cartografici</c> — canone cartografia / DPS
/// | <c>contratto_ore</c> — pacchetto ore prepagate
/// | <c>assistenza_costruttore</c> — aperto, senza scadenza
/// | <c>contratto_base</c> — durata 1 anno
///
/// Per i contratti <c>careplan</c> sono valorizzati <see cref="Livello"/> e <see cref="Opzione"/>.
/// I contratti <c>assistenza</c> e <c>contratto_ore</c> tracciano le ore residue.
/// I contratti <c>assistenza_costruttore</c> hanno <see cref="DataScadenza"/> = MaxValue (aperto).
/// </summary>
public class Contratto
{
    public int Id { get; set; }

    [MaxLength(8)] public string ImpiantoId { get; set; } = "";
    [ForeignKey(nameof(ImpiantoId))]
    public Impianto? Impianto { get; set; }

    /// <summary>Slug originale (lic / man / ass / cpp / car / ore / cos / bas).</summary>
    [MaxLength(8)] public string Slug { get; set; } = "";

    /// <summary>
    /// Causale canonica figlia di "Servizi" (riunione 2026-05-07 §3).
    /// Valori ammessi: licenza, assistenza, manutenzione, careplan,
    /// canoni_cartografici, contratto_ore, assistenza_costruttore, contratto_base.
    /// </summary>
    [MaxLength(30)] public string TipoCanonico { get; set; } = "licenza";

    /// <summary>Etichetta visiva (es. "Licenza", "Assistenza", "Care Plan Enterprise A").</summary>
    [MaxLength(60)] public string Tipo { get; set; } = "";

    [MaxLength(20)] public string Stato { get; set; } = "";
    public bool Pagato { get; set; }
    public decimal Prezzo { get; set; }
    public DateOnly DataAttivazione { get; set; }
    public DateOnly DataScadenza { get; set; }
    public int Solleciti { get; set; }

    /// <summary>True per contratti aperti (assistenza_costruttore): la scadenza è ignorata.</summary>
    public bool ScadenzaAperta { get; set; }

    // ── Ore (per assistenza e contratto_ore) ──
    public int? OreAssistenzaTotali { get; set; }
    public int? OreAssistenzaResidue { get; set; }

    // ── Care Plan Protection (solo per Tipo = careplan) ──
    /// <summary>Essential | Professional | Enterprise (null per non-CPP).</summary>
    [MaxLength(20)] public string? Livello { get; set; }
    /// <summary>A (completo) | B (backup autonomo) | C (autonomia estesa).</summary>
    [MaxLength(2)]  public string? Opzione { get; set; }
    public decimal? CanoneAnnuo { get; set; }
    public bool RinnovoAutomatico { get; set; }
    public int GiorniPreavvisoDisdetta { get; set; } = 60;

    // ── Cartografia / canoni cartografici ──
    /// <summary>Codice cartografia (es. provincia, regione, area DPS).</summary>
    [MaxLength(40)] public string? AreaCartografica { get; set; }
    public decimal? CanoneCartografico { get; set; }

    /// <summary>Ordine/commessa di vendita generante il contratto (se proveniente da Nav).</summary>
    public int? OrdineId { get; set; }

    /// <summary>
    /// "Contratto origine" cross-rinnovi (riunione 2026-05-07 §4: proposta Leonardo).
    /// Identificativo stabile che resta uguale a tutti i rinnovi successivi del medesimo
    /// rapporto contrattuale (analogo della "commessa origine"). Self-FK.
    /// </summary>
    public int? ContrattoOrigineId { get; set; }
}
