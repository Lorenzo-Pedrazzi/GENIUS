using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EBatchConsole.Domain;

/// <summary>
/// Ordine di vendita / Commessa. Crea contratto di licenza e assistenza
/// (flusso PDF Produzione). Il numero commessa è quello inserito su TSE/Nav.
/// </summary>
public class Ordine
{
    public int Id { get; set; }

    [MaxLength(40)] public string NumeroCommessa { get; set; } = "";
    [MaxLength(8)]  public string ClienteId { get; set; } = "";
    [ForeignKey(nameof(ClienteId))]
    public Cliente? Cliente { get; set; }

    [MaxLength(280)] public string Descrizione { get; set; } = "";
    public DateOnly Data { get; set; }
    public decimal Importo { get; set; }
    [MaxLength(40)] public string MetodoPagamento { get; set; } = "Bonifico SEPA";
    [MaxLength(500)] public string Note { get; set; } = "";

    [MaxLength(20)] public string Stato { get; set; } = "aperto"; // aperto | confermato | evaso | annullato

    /// <summary>Riferimento esterno gestionale (TSE / Nav).</summary>
    [MaxLength(40)] public string? RifNav { get; set; }
    [MaxLength(40)] public string? RifTse { get; set; }
}

/// <summary>
/// Progetto interno con cliente, settore, durata. Distinto dall'ordine: un cliente
/// può avere più progetti (es. un revamp impianto, una nuova installazione).
/// </summary>
public class Progetto
{
    public int Id { get; set; }
    [MaxLength(8)] public string ClienteId { get; set; } = "";
    [ForeignKey(nameof(ClienteId))]
    public Cliente? Cliente { get; set; }

    [MaxLength(280)] public string Descrizione { get; set; } = "";
    [MaxLength(80)]  public string Settore { get; set; } = "";
    public DateOnly DataInizio { get; set; }
    public DateOnly? DataFine { get; set; }
    [MaxLength(20)] public string Stato { get; set; } = "attivo"; // attivo | completato | sospeso
}

/// <summary>
/// Anomalia rilevata. Può essere un'eccezione del software EBATCH (lato impianto) o
/// d'impianto (PLC, hardware). Inoltrata via heartbeat.
/// </summary>
public class Anomalia
{
    public int Id { get; set; }
    [MaxLength(8)] public string ImpiantoId { get; set; } = "";
    [ForeignKey(nameof(ImpiantoId))]
    public Impianto? Impianto { get; set; }

    public DateTime Ts { get; set; }
    /// <summary>info | warn | error | critical</summary>
    [MaxLength(10)]  public string Livello { get; set; } = "warn";
    /// <summary>ebatch | impianto</summary>
    [MaxLength(20)]  public string Origine { get; set; } = "ebatch";
    [MaxLength(40)]  public string Codice { get; set; } = "";
    [MaxLength(280)] public string Descrizione { get; set; } = "";
    public bool Risolta { get; set; }
    public DateTime? RisoltaIl { get; set; }
    [MaxLength(120)] public string? RisoltaDa { get; set; }
}

/// <summary>
/// Ticket Teleassist (frontline). Stati: da_completare → in_corso → completato.
/// Ore previste (preventive) vs ore registrate (consuntive — alimentate da gestionale ext).
/// </summary>
public class Ticket
{
    public int Id { get; set; }

    [MaxLength(40)] public string Numero { get; set; } = ""; // es. T-2026-0042
    [MaxLength(8)]  public string? ImpiantoId { get; set; }
    [ForeignKey(nameof(ImpiantoId))]
    public Impianto? Impianto { get; set; }

    [MaxLength(8)]  public string? ClienteId { get; set; }
    [ForeignKey(nameof(ClienteId))]
    public Cliente? Cliente { get; set; }

    [MaxLength(180)] public string Titolo { get; set; } = "";
    [MaxLength(500)] public string Descrizione { get; set; } = "";

    /// <summary>Causale/motivo richiesta cliente (riunione 2026-05-07 §5).</summary>
    [MaxLength(280)] public string Motivo { get; set; } = "";

    /// <summary>da_completare | in_corso | completato | annullato</summary>
    [MaxLength(20)] public string Stato { get; set; } = "da_completare";

    /// <summary>1 = bassa, 2 = normale, 3 = alta, 4 = critica.</summary>
    public int Priorita { get; set; } = 2;

    [MaxLength(120)] public string? AssegnatoA { get; set; }
    [MaxLength(120)] public string ApertoDa { get; set; } = "";

    /// <summary>Username del Service Manager che ha assegnato il ticket (riunione: figura gestionale, non tecnico).</summary>
    [MaxLength(120)] public string? AssegnatoDa { get; set; }

    /// <summary>Riferimento al contratto verificato all'apertura ticket (riunione §5).</summary>
    public int? ContrattoId { get; set; }

    public DateTime Ts { get; set; }
    public DateTime? PresoInCarico { get; set; }
    public DateTime? Completato { get; set; }

    public int? OrePreviste { get; set; }
    public decimal? OreUsate { get; set; }

    /// <summary>True se la sessione lavoro è attualmente in corso (timer attivo).</summary>
    public bool TimerInCorso { get; set; }
    public DateTime? TimerInizio { get; set; }
}

/// <summary>
/// Sessione di lavoro su un ticket: traccia inizio/fine attività del tecnico
/// (riunione 2026-05-07 §6: "Inizio attività, fine"). Le ore confluiscono nel sistema
/// cartellino esterno tramite IIntegrationStubsService.InviaOreCartellinoAsync.
/// </summary>
public class TicketSessione
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    [ForeignKey(nameof(TicketId))]
    public Ticket? Ticket { get; set; }

    [MaxLength(120)] public string Tecnico { get; set; } = "";
    /// <summary>"interno" | "esterno" (service esterno con accesso al sistema).</summary>
    [MaxLength(20)] public string Tipo { get; set; } = "interno";

    public DateTime Inizio { get; set; }
    public DateTime? Fine { get; set; }
    public decimal? Ore { get; set; }

    [MaxLength(280)] public string? Descrizione { get; set; }

    /// <summary>True se le ore sono già state inviate al sistema cartellino esterno.</summary>
    public bool InviataCartellino { get; set; }
}
