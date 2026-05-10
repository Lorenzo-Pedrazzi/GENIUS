using EBatchConsole.Data;
using EBatchConsole.Domain;
using Microsoft.EntityFrameworkCore;

namespace EBatchConsole.Services;

public interface IStoricoService
{
    Task<List<VersioneRelease>> VersioniAsync(string impiantoId, string kind);
    Task<List<BackupRecord>> BackupAsync(string impiantoId);
    Task<List<Assistenza>> AssistenzeAsync(string impiantoId);
    Task<List<Sollecito>> SollecitiAsync(string impiantoId, string contrattoSlug);

    Task RegistraVersioneAsync(VersioneRelease v);
    Task<BackupRecord> EseguiBackupAsync(string impiantoId);
    Task RegistraAssistenzaAsync(Assistenza a);
}

public class StoricoService(ApplicationDbContext db, IAuditService audit) : IStoricoService
{
    public Task<List<VersioneRelease>> VersioniAsync(string impiantoId, string kind) =>
        db.VersioniRelease.AsNoTracking()
            .Where(v => v.ImpiantoId == impiantoId && v.Kind == kind)
            .OrderByDescending(v => v.Data).ToListAsync();

    public Task<List<BackupRecord>> BackupAsync(string impiantoId) =>
        db.Backup.AsNoTracking()
            .Where(b => b.ImpiantoId == impiantoId)
            .OrderByDescending(b => b.Data).ToListAsync();

    public Task<List<Assistenza>> AssistenzeAsync(string impiantoId) =>
        db.Assistenze.AsNoTracking()
            .Where(a => a.ImpiantoId == impiantoId)
            .OrderByDescending(a => a.Data).ToListAsync();

    public Task<List<Sollecito>> SollecitiAsync(string impiantoId, string contrattoSlug) =>
        db.Solleciti.AsNoTracking()
            .Where(s => s.ImpiantoId == impiantoId && s.ContrattoSlug == contrattoSlug)
            .OrderBy(s => s.Data).ToListAsync();

    public async Task RegistraVersioneAsync(VersioneRelease v)
    {
        // aggiorna anche la versione corrente sull'impianto
        var imp = await db.Impianti.FindAsync(v.ImpiantoId);
        if (imp is null) return;
        db.VersioniRelease.Add(v);
        if (v.Kind == "plc") imp.PlcVer = v.Versione;
        else if (v.Kind == "eb") imp.EbatchVer = v.Versione;
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE",
            $"Registrata release {(v.Kind == "plc" ? "PLC" : "EBATCH")} {v.Versione} su impianto {v.ImpiantoId}");
    }

    /// <summary>
    /// Simula un backup: crea il record con esito ok 90% delle volte, dimensione casuale,
    /// e aggiorna l'ultimoBackup dell'impianto.
    /// </summary>
    public async Task<BackupRecord> EseguiBackupAsync(string impiantoId)
    {
        var imp = await db.Impianti.FindAsync(impiantoId)
            ?? throw new InvalidOperationException($"Impianto {impiantoId} non trovato");
        var now = DateTime.UtcNow;
        var rng = new Random();
        var ok = rng.Next(10) > 0;
        var sizeGb = 0.5 + rng.NextDouble() * 3.0;
        var durSec = 240 + rng.Next(540);
        var rec = new BackupRecord
        {
            ImpiantoId = impiantoId,
            Data = now,
            Esito = ok ? "ok" : "errore",
            Dimensione = $"{sizeGb:F2} GB",
            Durata = $"{durSec / 60}m {durSec % 60}s",
        };
        db.Backup.Add(rec);
        if (ok)
        {
            imp.UltimoBackup = now;
            imp.BackupOk = true;
        }
        else
        {
            imp.BackupOk = false;
        }
        await db.SaveChangesAsync();
        await audit.LogAsync("BACKUP_REQ",
            $"Backup manuale impianto {impiantoId}: {rec.Esito}, {rec.Dimensione}, {rec.Durata}",
            ok ? "info" : "error");
        return rec;
    }

    public async Task RegistraAssistenzaAsync(Assistenza a)
    {
        db.Assistenze.Add(a);
        // aggiorna ore totali sull'impianto
        var imp = await db.Impianti.FindAsync(a.ImpiantoId);
        if (imp is not null) imp.OreAssistenzaTot += a.Ore;
        await db.SaveChangesAsync();
        await audit.LogAsync("CREATE",
            $"Nuovo intervento assistenza ({a.Ore}h) su impianto {a.ImpiantoId}: {a.Titolo}");
    }
}

public interface IFilesService
{
    Task<List<FileAllegato>> ByImpiantoAsync(string impiantoId);
    Task<FileAllegato?> GetAsync(int id);
    Task AddAsync(FileAllegato f);
    Task DeleteAsync(int id);
}

public class FilesService(ApplicationDbContext db, IAuditService audit) : IFilesService
{
    public Task<List<FileAllegato>> ByImpiantoAsync(string impiantoId) =>
        db.Files.AsNoTracking()
            .Where(f => f.ImpiantoId == impiantoId)
            .OrderByDescending(f => f.Data).ToListAsync();

    public Task<FileAllegato?> GetAsync(int id) =>
        db.Files.AsNoTracking().FirstOrDefaultAsync(f => f.Id == id);

    public async Task AddAsync(FileAllegato f)
    {
        db.Files.Add(f);
        await db.SaveChangesAsync();
        await audit.LogAsync("CREATE",
            $"Caricato file '{f.Nome}' ({f.Size}) su impianto {f.ImpiantoId}");
    }

    public async Task DeleteAsync(int id)
    {
        var f = await db.Files.FindAsync(id);
        if (f is null) return;
        db.Files.Remove(f);
        await db.SaveChangesAsync();
        await audit.LogAsync("DELETE", $"Eliminato file '{f.Nome}' da impianto {f.ImpiantoId}", "warn");
    }
}

public interface ILogService
{
    Task<List<LogSitoEntry>> LogSitoAsync();
    Task<List<LogEbatchEntry>> LogEbatchAsync();
    Task<List<PermessoArea>> PermessiAsync();
    Task UpdatePermessoAsync(PermessoArea p);
}

public class LogService(ApplicationDbContext db, IAuditService audit) : ILogService
{
    public Task<List<LogSitoEntry>> LogSitoAsync() =>
        db.LogSito.AsNoTracking().OrderByDescending(l => l.Ts).ToListAsync();

    public Task<List<LogEbatchEntry>> LogEbatchAsync() =>
        db.LogEbatch.AsNoTracking().OrderByDescending(l => l.Ts).ToListAsync();

    public Task<List<PermessoArea>> PermessiAsync() =>
        db.Permessi.AsNoTracking().OrderBy(p => p.Id).ToListAsync();

    public async Task UpdatePermessoAsync(PermessoArea p)
    {
        var ex = await db.Permessi.FindAsync(p.Id);
        if (ex is null) return;
        db.Entry(ex).CurrentValues.SetValues(p);
        await db.SaveChangesAsync();
        await audit.LogAsync("PERM_CHANGE", $"Modificati permessi area '{p.Area}'", "warn");
    }
}
