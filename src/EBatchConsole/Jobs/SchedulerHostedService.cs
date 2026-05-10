using System.Diagnostics;
using EBatchConsole.Data;
using EBatchConsole.Domain;
using EBatchConsole.Services;
using Microsoft.EntityFrameworkCore;

namespace EBatchConsole.Jobs;

/// <summary>
/// Worker che orchestra l'esecuzione periodica dei <see cref="IBackgroundJob"/>.
/// Gira ogni <c>SchedulerIntervalloMinuti</c> (default 1 min). Per ogni job
/// chiede <c>DovrebbeRunNow</c> e se SÌ lo esegue creando uno scope DI scoped.
/// Ogni esecuzione viene tracciata in <see cref="JobRun"/>.
/// </summary>
public class SchedulerHostedService(
    IServiceScopeFactory scopeFactory,
    ILogger<SchedulerHostedService> log) : BackgroundService
{
    /// <summary>Lista dei nomi dei job registrati.</summary>
    public static readonly string[] JobNames =
    {
        "MarcaImpiantiOffline",
        "RicalcolaStatiLicenze",
        "RicalcolaStatiContratti",
        "RicalcolaStatiCarePlan",
        "SollecitiAutomatici",
        "GeneraReportSemestraliDovuti",
        "RetentionLog",
        "PromemoriaCheckUp",
    };

    /// <summary>Permette al UI / endpoint admin di chiedere "esegui subito" un job.</summary>
    public Task<JobRun> ExecuteOnceAsync(string nomeJob, CancellationToken ct = default) =>
        EseguiJobAsync(nomeJob, true, ct);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // attesa iniziale: lascia che migration + seed terminino
        try { await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken); }
        catch (OperationCanceledException) { return; }

        while (!stoppingToken.IsCancellationRequested)
        {
            int intervallo = 1;
            try
            {
                using var scope = scopeFactory.CreateScope();
                var varSvc = scope.ServiceProvider.GetRequiredService<IVariabiliSistemaService>();
                var v = await varSvc.GetAsync();
                intervallo = Math.Max(1, v.SchedulerIntervalloMinuti);

                if (v.SchedulerAbilitato)
                {
                    foreach (var nome in JobNames)
                    {
                        if (stoppingToken.IsCancellationRequested) break;
                        await EseguiJobAsync(nome, false, stoppingToken);
                    }
                }
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Scheduler tick fallito");
            }

            try
            {
                await Task.Delay(TimeSpan.FromMinutes(intervallo), stoppingToken);
            }
            catch (OperationCanceledException) { return; }
        }
    }

    private async Task<JobRun> EseguiJobAsync(string nomeJob, bool forzato, CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var sp = scope.ServiceProvider;
        var db = sp.GetRequiredService<ApplicationDbContext>();
        var jobs = sp.GetServices<IBackgroundJob>().ToList();
        var job = jobs.FirstOrDefault(j => j.Nome == nomeJob);

        if (job is null)
        {
            log.LogWarning("Job '{Nome}' non registrato", nomeJob);
            return new JobRun { JobNome = nomeJob, Esito = "saltato", Errore = "Job non registrato" };
        }

        var ultimo = await db.JobRuns.AsNoTracking()
            .Where(r => r.JobNome == nomeJob && r.Esito == "ok")
            .OrderByDescending(r => r.InizioUtc)
            .Select(r => (DateTime?)r.InizioUtc)
            .FirstOrDefaultAsync(ct);

        var nowUtc = DateTime.UtcNow;
        if (!forzato && !job.DovrebbeRunNow(nowUtc, ultimo))
            return new JobRun { JobNome = nomeJob, Esito = "saltato" };

        var sw = Stopwatch.StartNew();
        var run = new JobRun
        {
            JobNome = nomeJob, InizioUtc = nowUtc, Esito = "ok",
        };
        try
        {
            var outcome = await job.RunAsync(ct);
            sw.Stop();
            run.FineUtc = DateTime.UtcNow;
            run.DurataMs = (int)sw.ElapsedMilliseconds;
            run.Modifiche = outcome.Modifiche;
            run.Riepilogo = outcome.Riepilogo;
            log.LogInformation("Job {Nome}: {Modifiche} modifiche in {Ms}ms — {Riepilogo}",
                nomeJob, outcome.Modifiche, run.DurataMs, outcome.Riepilogo);
        }
        catch (Exception ex)
        {
            sw.Stop();
            run.FineUtc = DateTime.UtcNow;
            run.DurataMs = (int)sw.ElapsedMilliseconds;
            run.Esito = "errore";
            run.Errore = ex.Message;
            log.LogError(ex, "Job {Nome} fallito", nomeJob);
        }

        try
        {
            db.JobRuns.Add(run);
            await db.SaveChangesAsync(ct);
            sp.GetRequiredService<IUiNotifier>().Notify(UiTopics.Jobs);
        }
        catch (Exception ex2)
        {
            log.LogError(ex2, "Impossibile salvare JobRun {Nome}", nomeJob);
        }
        return run;
    }
}
