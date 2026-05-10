namespace EBatchConsole.Domain;

/// <summary>
/// Ruoli applicativi.
///
/// Permessi sintetici:
///   Admin             → tutto
///   Amministrazione   → contratti, rinnovi, fatture, bilancio, blocco cliente
///   Commerciale       → clienti, ordini/commesse, solleciti, bilancio
///   Tecnico           → impianti, contratti (lettura), assistenze, anomalie. NO bilancio.
///   Produzione        → planner ticket, anomalie, pianificazione interventi, bilancio
///   Postvendita       → planner ticket + interfacce CarePlan + supporto operativo
///   ServiceManager    → assegnazione ticket ai tecnici (figura gestionale, riunione 2026-05-07: "non serve un tecnico per fare il manager service")
///   FrontLine         → apertura ticket (risposta telefonica, riunione 2026-05-07 §5)
///   ServiceEsterno    → tecnico esterno che inserisce ore (riunione: "ai service esterni")
///   Viewer            → sola lettura
///   Cliente           → vista cliente (solo i propri impianti)
/// </summary>
public static class Ruoli
{
    public const string Admin = "Admin";
    public const string Tecnico = "Tecnico";
    public const string Amministrazione = "Amministrazione";
    public const string Commerciale = "Commerciale";
    public const string Produzione = "Produzione";
    public const string Postvendita = "Postvendita";
    public const string ServiceManager = "ServiceManager";
    public const string FrontLine = "FrontLine";
    public const string ServiceEsterno = "ServiceEsterno";
    public const string Viewer = "Viewer";
    public const string Cliente = "Cliente";

    public static readonly string[] All =
        { Admin, Tecnico, Amministrazione, Commerciale, Produzione, Postvendita,
          ServiceManager, FrontLine, ServiceEsterno, Viewer, Cliente };

    public static readonly string[] Interni =
        { Admin, Tecnico, Amministrazione, Commerciale, Produzione, Postvendita,
          ServiceManager, FrontLine, Viewer };

    /// <summary>Ruoli che possono leggere il bilancio (importi, fatturati, ordini valorizzati).</summary>
    public static readonly string[] LettoriBilancio =
        { Admin, Amministrazione, Commerciale, Produzione };

    /// <summary>Ruoli che gestiscono il planner ticket (lavorano sui ticket).</summary>
    public static readonly string[] OperatoriTicket =
        { Admin, Tecnico, Postvendita, Produzione, ServiceManager, FrontLine, ServiceEsterno };

    /// <summary>Ruoli che possono <b>aprire</b> un ticket (front line + assistenza).</summary>
    public static readonly string[] ApreTicket =
        { Admin, FrontLine, Tecnico, Postvendita, Produzione, ServiceManager, Amministrazione };

    /// <summary>Ruoli che possono <b>assegnare</b> un ticket a un tecnico.</summary>
    public static readonly string[] AssegnaTicket =
        { Admin, ServiceManager };

    /// <summary>Ruoli che possono <b>lavorare</b> un ticket (tecnici interni + esterni).</summary>
    public static readonly string[] LavoraTicket =
        { Admin, Tecnico, Postvendita, Produzione, ServiceEsterno };

    /// <summary>Ruoli che gestiscono ordini/commesse e progetti.</summary>
    public static readonly string[] GestoriOrdini =
        { Admin, Amministrazione, Commerciale, Produzione };

    /// <summary>Ruoli che possono bloccare/sbloccare clienti (riunione: solo amministrazione).</summary>
    public static readonly string[] BloccaCliente =
        { Admin, Amministrazione };
}

public class DateProvider
{
    /// <summary>Data "ora" usata nei calcoli — fissa al 2026-04-29 per compat con il mock.</summary>
    public DateTime Now => new(2026, 4, 29, 12, 0, 0, DateTimeKind.Utc);
    public DateOnly Today => DateOnly.FromDateTime(Now);

    public int GiorniAScadenza(DateOnly d) => (d.ToDateTime(TimeOnly.MinValue) - Now.Date).Days;
}
