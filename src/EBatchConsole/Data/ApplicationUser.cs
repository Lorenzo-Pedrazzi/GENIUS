using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace EBatchConsole.Data;

/// <summary>
/// Utente applicativo. Estende IdentityUser con i campi previsti dalle spec PDF:
///   - Stato: attivo | sospeso | invitato | bloccato
///   - DnAd: distinguished name LDAP (popolato per utenti AD)
///   - Bloccato: condizione di blocco indipendente da sospeso (es. mfa fallita,
///     tentativi multipli, decisione amministrativa)
///   - PreferenzeUI: density, palette, lingua, tema chiaro/scuro
/// </summary>
public class ApplicationUser : IdentityUser
{
    [MaxLength(120)] public string DisplayName { get; set; } = "";

    /// <summary>Admin | Tecnico | Amministrazione | Commerciale | Produzione | Postvendita | Viewer | Cliente</summary>
    [MaxLength(30)] public string Ruolo { get; set; } = "Viewer";

    [MaxLength(8)] public string? ClienteId { get; set; }

    /// <summary>attivo | sospeso | invitato | bloccato</summary>
    [MaxLength(20)] public string Stato { get; set; } = "attivo";

    /// <summary>true se l'utente ha la flag Bloccato (condizioni speciali).</summary>
    public bool Bloccato { get; set; }
    [MaxLength(280)] public string? MotivoBlocco { get; set; }

    public DateTime? UltimoAccesso { get; set; }

    /// <summary>Distinguished Name AD/LDAP (presente se l'utente è autenticato via AD).</summary>
    [MaxLength(280)] public string? DnAd { get; set; }

    /// <summary>"local" | "ad" — provider che ha autenticato l'utente l'ultima volta.</summary>
    [MaxLength(10)] public string ProviderAuth { get; set; } = "local";

    // ── Preferenze UI ──
    [MaxLength(20)] public string Density { get; set; } = "comfortable";
    [MaxLength(20)] public string Palette { get; set; } = "ink";
    [MaxLength(10)] public string Tema { get; set; } = "auto"; // light | dark | auto
    [MaxLength(5)]  public string Lingua { get; set; } = "it";

    [MaxLength(300)] public string KpisCsv { get; set; } = "plc,eb,ass,backup,files,api";
}
