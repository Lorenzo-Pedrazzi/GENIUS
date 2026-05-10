using EBatchConsole.Data;
using EBatchConsole.Domain;
using Microsoft.EntityFrameworkCore;

namespace EBatchConsole.Services;

/// <summary>
/// Tab in-app stile Notion: ogni utente ha la sua barra di tab persistita su DB.
/// I link "internal" cliccati dentro le note aprono un tab nuovo a fianco invece di
/// sostituire la pagina corrente. Refresh non perde lo stato.
/// </summary>
public interface ITabService
{
    Task<List<UserTab>> GetByOwnerAsync(string ownerId);

    /// <summary>
    /// Apre (o riattiva se già aperta) la route per l'utente.
    /// Idempotente: se esiste già un tab con quella route, viene attivato senza duplicare.
    /// </summary>
    Task<UserTab> OpenAsync(string ownerId, string route, string titolo, string icona = "📄");

    /// <summary>Attiva un tab specifico, disattivando tutti gli altri dell'utente.</summary>
    Task ActivateAsync(string ownerId, int tabId);

    Task CloseAsync(string ownerId, int tabId);
    Task CloseAllAsync(string ownerId);
    Task RinominaAsync(string ownerId, int tabId, string titolo);
    Task ReorderAsync(string ownerId, IEnumerable<int> idsInOrdine);
}

public class TabService(ApplicationDbContext db) : ITabService
{
    public Task<List<UserTab>> GetByOwnerAsync(string ownerId) =>
        db.UserTabs.AsNoTracking()
            .Where(t => t.OwnerId == ownerId)
            .OrderBy(t => t.Ordine).ThenBy(t => t.Id)
            .ToListAsync();

    public async Task<UserTab> OpenAsync(string ownerId, string route, string titolo, string icona = "📄")
    {
        var tabs = await db.UserTabs.Where(t => t.OwnerId == ownerId).ToListAsync();

        var existing = tabs.FirstOrDefault(t => t.Route == route);
        if (existing is not null)
        {
            foreach (var t in tabs) t.Attivo = (t.Id == existing.Id);
            existing.Titolo = string.IsNullOrWhiteSpace(titolo) ? existing.Titolo : titolo;
            await db.SaveChangesAsync();
            return existing;
        }

        foreach (var t in tabs) t.Attivo = false;
        var nextOrd = (tabs.Select(t => (int?)t.Ordine).Max() ?? 0) + 1;
        var nu = new UserTab
        {
            OwnerId = ownerId,
            Route = route,
            Titolo = string.IsNullOrWhiteSpace(titolo) ? route : titolo,
            Icona = string.IsNullOrEmpty(icona) ? "📄" : icona,
            Ordine = nextOrd,
            Attivo = true,
            ApertoIl = DateTime.UtcNow,
        };
        db.UserTabs.Add(nu);
        await db.SaveChangesAsync();
        return nu;
    }

    public async Task ActivateAsync(string ownerId, int tabId)
    {
        var tabs = await db.UserTabs.Where(t => t.OwnerId == ownerId).ToListAsync();
        bool found = false;
        foreach (var t in tabs)
        {
            var nowAttivo = t.Id == tabId;
            if (nowAttivo) found = true;
            t.Attivo = nowAttivo;
        }
        if (found) await db.SaveChangesAsync();
    }

    public async Task CloseAsync(string ownerId, int tabId)
    {
        var t = await db.UserTabs.FirstOrDefaultAsync(x => x.Id == tabId && x.OwnerId == ownerId);
        if (t is null) return;
        bool eraAttivo = t.Attivo;
        db.UserTabs.Remove(t);
        await db.SaveChangesAsync();

        if (eraAttivo)
        {
            // Attiva il tab più vicino (precedente in ordine, fallback al primo).
            var rimasti = await db.UserTabs.Where(x => x.OwnerId == ownerId)
                .OrderBy(x => x.Ordine).ToListAsync();
            var nuovoAttivo = rimasti.LastOrDefault(x => x.Ordine < t.Ordine) ?? rimasti.FirstOrDefault();
            if (nuovoAttivo is not null)
            {
                nuovoAttivo.Attivo = true;
                await db.SaveChangesAsync();
            }
        }
    }

    public async Task CloseAllAsync(string ownerId)
    {
        var all = await db.UserTabs.Where(t => t.OwnerId == ownerId).ToListAsync();
        if (all.Count == 0) return;
        db.UserTabs.RemoveRange(all);
        await db.SaveChangesAsync();
    }

    public async Task RinominaAsync(string ownerId, int tabId, string titolo)
    {
        var t = await db.UserTabs.FirstOrDefaultAsync(x => x.Id == tabId && x.OwnerId == ownerId);
        if (t is null || string.IsNullOrWhiteSpace(titolo)) return;
        t.Titolo = titolo.Trim();
        await db.SaveChangesAsync();
    }

    public async Task ReorderAsync(string ownerId, IEnumerable<int> idsInOrdine)
    {
        var ids = idsInOrdine.ToArray();
        var tabs = await db.UserTabs.Where(t => t.OwnerId == ownerId && ids.Contains(t.Id)).ToListAsync();
        for (int i = 0; i < ids.Length; i++)
        {
            var t = tabs.FirstOrDefault(x => x.Id == ids[i]);
            if (t is null) continue;
            t.Ordine = i + 1;
        }
        await db.SaveChangesAsync();
    }
}
