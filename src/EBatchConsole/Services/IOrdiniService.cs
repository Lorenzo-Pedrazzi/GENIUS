using EBatchConsole.Data;
using EBatchConsole.Domain;
using Microsoft.EntityFrameworkCore;

namespace EBatchConsole.Services;

public interface IOrdiniService
{
    Task<List<Ordine>> AllAsync();
    Task<Ordine?> GetAsync(int id);
    Task<int> CreateAsync(Ordine o);
    Task UpdateAsync(Ordine o);
    Task DeleteAsync(int id);
}

public class OrdiniService(ApplicationDbContext db, IAuditService audit) : IOrdiniService
{
    public Task<List<Ordine>> AllAsync() =>
        db.Ordini.AsNoTracking().OrderByDescending(o => o.Data).ToListAsync();

    public Task<Ordine?> GetAsync(int id) =>
        db.Ordini.AsNoTracking().FirstOrDefaultAsync(o => o.Id == id);

    public async Task<int> CreateAsync(Ordine o)
    {
        if (string.IsNullOrEmpty(o.NumeroCommessa))
            o.NumeroCommessa = $"CM-{DateTime.UtcNow:yyyyMM}-{Random.Shared.Next(1000, 9999)}";
        db.Ordini.Add(o);
        await db.SaveChangesAsync();
        await audit.LogAsync("CREATE", $"Creato ordine/commessa {o.NumeroCommessa} (€ {o.Importo:N0})");
        return o.Id;
    }

    public async Task UpdateAsync(Ordine o)
    {
        var ex = await db.Ordini.FindAsync(o.Id);
        if (ex is null) return;
        db.Entry(ex).CurrentValues.SetValues(o);
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Aggiornato ordine {o.NumeroCommessa}");
    }

    public async Task DeleteAsync(int id)
    {
        var o = await db.Ordini.FindAsync(id);
        if (o is null) return;
        db.Ordini.Remove(o);
        await db.SaveChangesAsync();
        await audit.LogAsync("DELETE", $"Eliminato ordine {o.NumeroCommessa}", "warn");
    }
}

public interface IProgettiService
{
    Task<List<Progetto>> AllAsync();
    Task<Progetto?> GetAsync(int id);
    Task<int> CreateAsync(Progetto p);
    Task UpdateAsync(Progetto p);
    Task DeleteAsync(int id);
}

public class ProgettiService(ApplicationDbContext db, IAuditService audit) : IProgettiService
{
    public Task<List<Progetto>> AllAsync() =>
        db.Progetti.AsNoTracking().OrderByDescending(p => p.DataInizio).ToListAsync();

    public Task<Progetto?> GetAsync(int id) =>
        db.Progetti.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

    public async Task<int> CreateAsync(Progetto p)
    {
        db.Progetti.Add(p);
        await db.SaveChangesAsync();
        await audit.LogAsync("CREATE", $"Creato progetto '{p.Descrizione}' (cliente {p.ClienteId})");
        return p.Id;
    }

    public async Task UpdateAsync(Progetto p)
    {
        var ex = await db.Progetti.FindAsync(p.Id);
        if (ex is null) return;
        db.Entry(ex).CurrentValues.SetValues(p);
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Aggiornato progetto {p.Id}");
    }

    public async Task DeleteAsync(int id)
    {
        var p = await db.Progetti.FindAsync(id);
        if (p is null) return;
        db.Progetti.Remove(p);
        await db.SaveChangesAsync();
        await audit.LogAsync("DELETE", $"Eliminato progetto {id}", "warn");
    }
}

public interface IAnomalieService
{
    Task<List<Anomalia>> AllAsync(string? impiantoId = null);
    Task<int> AddAsync(Anomalia a);
    Task RisolviAsync(int id, string risoltaDa);
}

public class AnomalieService(ApplicationDbContext db, IAuditService audit) : IAnomalieService
{
    public Task<List<Anomalia>> AllAsync(string? impiantoId = null)
    {
        IQueryable<Anomalia> q = db.Anomalie.AsNoTracking();
        if (!string.IsNullOrEmpty(impiantoId)) q = q.Where(a => a.ImpiantoId == impiantoId);
        return q.OrderByDescending(a => a.Ts).ToListAsync();
    }

    public async Task<int> AddAsync(Anomalia a)
    {
        if (a.Ts == default) a.Ts = DateTime.UtcNow;
        db.Anomalie.Add(a);
        await db.SaveChangesAsync();
        await audit.LogAsync("CREATE", $"Anomalia {a.Codice} su impianto {a.ImpiantoId}: {a.Descrizione}", a.Livello);
        return a.Id;
    }

    public async Task RisolviAsync(int id, string risoltaDa)
    {
        var a = await db.Anomalie.FindAsync(id);
        if (a is null) return;
        a.Risolta = true;
        a.RisoltaIl = DateTime.UtcNow;
        a.RisoltaDa = risoltaDa;
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Anomalia {id} risolta da {risoltaDa}");
    }
}
