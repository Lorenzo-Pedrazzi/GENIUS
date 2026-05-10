namespace EBatchConsole.Services;

/// <summary>
/// Notifica le pagine UI quando un job batch ha modificato lo stato di una entità.
/// Le pagine si sottoscrivono in <c>OnInitialized</c> e si auto-ricaricano via
/// <c>InvokeAsync(StateHasChanged)</c>. Singleton (vive per tutta l'app).
/// </summary>
public interface IUiNotifier
{
    event Action<string>? OnEntityChanged;
    void Notify(string topic);
}

public class UiNotifier : IUiNotifier
{
    public event Action<string>? OnEntityChanged;
    public void Notify(string topic) => OnEntityChanged?.Invoke(topic);
}

public static class UiTopics
{
    public const string Impianti = "impianti";
    public const string Licenze = "licenze";
    public const string Contratti = "contratti";
    public const string CarePlan = "careplan";
    public const string Solleciti = "solleciti";
    public const string Anomalie = "anomalie";
    public const string Tickets = "tickets";
    public const string LogSito = "log_sito";
    public const string Jobs = "jobs";
}
