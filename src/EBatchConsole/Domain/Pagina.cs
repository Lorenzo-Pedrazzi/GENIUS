using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EBatchConsole.Domain;

/// <summary>
/// Pagina personale di un utente. Sistema cartelle/file in stile Notion.
///
/// Ogni utente ha una gerarchia di pagine: <see cref="ParentId"/> punta al nodo padre
/// (null per le pagine root). Il contenuto è memorizzato in <see cref="ContentJson"/>
/// (Tiptap JSON: nodi, marks, attributi). I link interni sono nodi custom
/// <c>internalLink</c> con attributi <c>refType</c> (licenza|cliente|impianto|...) e
/// <c>refId</c>; alla render-time vengono risolti in href applicativi.
///
/// Slash menu (/) inserisce: heading, lista, table, mention utente, link interno.
/// Il "+" inline a inizio riga apre lo stesso menu.
/// </summary>
public class Pagina
{
    public int Id { get; set; }

    /// <summary>Owner della pagina (Identity user id). Le pagine sono private all'utente.</summary>
    [MaxLength(450), Required] public string OwnerId { get; set; } = "";

    /// <summary>Nodo padre nella gerarchia. null = pagina root dell'utente.</summary>
    public int? ParentId { get; set; }
    [ForeignKey(nameof(ParentId))]
    public Pagina? Parent { get; set; }

    /// <summary>True per nodi "cartella" (senza contenuto). Per pulizia UI.</summary>
    public bool IsCartella { get; set; }

    [MaxLength(180)] public string Titolo { get; set; } = "Senza titolo";

    /// <summary>Icona emoji o codice icona ("📄", "📁", etc.).</summary>
    [MaxLength(8)] public string Icona { get; set; } = "📄";

    /// <summary>Ordine relativo ai siblings.</summary>
    public int Ordine { get; set; }

    /// <summary>
    /// Contenuto Tiptap (ProseMirror JSON). Esempio minimo:
    /// <c>{"type":"doc","content":[{"type":"paragraph","content":[{"type":"text","text":"Hello"}]}]}</c>.
    /// </summary>
    [Column(TypeName = "jsonb")]
    public string? ContentJson { get; set; }

    public DateTime CreatoIl { get; set; } = DateTime.UtcNow;
    public DateTime ModificatoIl { get; set; } = DateTime.UtcNow;

    public List<Pagina> Children { get; set; } = new();
}

/// <summary>
/// Tab in-app aperta da un utente. Sistema Notion-style: i tab persistono lato server e
/// l'utente li vede sopra la TopBar. Ogni link "internal" cliccato dentro una pagina/note
/// apre un nuovo tab a fianco invece di sostituire la vista corrente.
/// </summary>
public class UserTab
{
    public int Id { get; set; }

    [MaxLength(450), Required] public string OwnerId { get; set; } = "";

    /// <summary>Url applicativa del tab (es. "/admin/licenze", "/note/42").</summary>
    [MaxLength(500), Required] public string Route { get; set; } = "";

    [MaxLength(120)] public string Titolo { get; set; } = "";

    /// <summary>Emoji/icona breve.</summary>
    [MaxLength(8)] public string Icona { get; set; } = "📄";

    public int Ordine { get; set; }

    /// <summary>True per il tab attualmente attivo dell'utente.</summary>
    public bool Attivo { get; set; }

    public DateTime ApertoIl { get; set; } = DateTime.UtcNow;
}
