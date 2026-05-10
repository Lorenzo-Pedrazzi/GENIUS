namespace EBatchConsole.Jobs;

public record JobOutcome(int Modifiche, string? Riepilogo);

/// <summary>
/// Job schedulato eseguito periodicamente dallo <see cref="SchedulerHostedService"/>.
/// Ogni implementazione è registrata come scoped (può iniettare DbContext) e viene
/// risolta al volo a ogni tick del scheduler.
/// </summary>
public interface IBackgroundJob
{
    /// <summary>Nome stabile del job (chiave per i log).</summary>
    string Nome { get; }

    /// <summary>Esegue una passata. Ritorna il numero di entità modificate + un riepilogo.</summary>
    Task<JobOutcome> RunAsync(CancellationToken ct);

    /// <summary>true se il job deve girare in questo tick (può essere "ogni N minuti", "alle 03:00", ecc.).</summary>
    bool DovrebbeRunNow(DateTime nowUtc, DateTime? ultimoRunUtc);
}
