using System.ComponentModel.DataAnnotations;

namespace EBatchConsole.Domain;

public class LogSitoEntry
{
    public int Id { get; set; }
    public DateTime Ts { get; set; }
    [MaxLength(10)]  public string Livello { get; set; } = "";
    [MaxLength(30)]  public string Azione { get; set; } = "";
    [MaxLength(60)]  public string Utente { get; set; } = "";
    [MaxLength(200)] public string Dettaglio { get; set; } = "";
    [MaxLength(40)]  public string Ip { get; set; } = "";
}

public class LogEbatchEntry
{
    public int Id { get; set; }
    public DateTime Ts { get; set; }
    public int Millis { get; set; }
    [MaxLength(10)]  public string Livello { get; set; } = "";
    [MaxLength(30)]  public string Codice { get; set; } = "";
    [MaxLength(8)]   public string ImpiantoId { get; set; } = "";
    [MaxLength(40)]  public string Tag { get; set; } = "";
    [MaxLength(20)]  public string Valore { get; set; } = "";
    [MaxLength(160)] public string Messaggio { get; set; } = "";
}

public class PermessoArea
{
    public int Id { get; set; }
    [MaxLength(80)] public string Area { get; set; } = "";
    [MaxLength(4)] public string Admin { get; set; } = "";
    [MaxLength(4)] public string Tecnico { get; set; } = "";
    [MaxLength(4)] public string Amministrazione { get; set; } = "";
    [MaxLength(4)] public string Commerciale { get; set; } = "";
    [MaxLength(4)] public string Viewer { get; set; } = "";
    [MaxLength(4)] public string Cliente { get; set; } = "";
}
