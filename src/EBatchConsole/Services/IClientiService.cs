using EBatchConsole.Data;
using EBatchConsole.Domain;
using Microsoft.EntityFrameworkCore;

namespace EBatchConsole.Services;

public interface IClientiService
{
    Task<List<Cliente>> AllAsync();
    Task<Cliente?> GetAsync(string id);
    Task<string> CreateAsync(Cliente c);
    Task UpdateAsync(Cliente c);
    Task DeleteAsync(string id);
    /// <summary>Blocca un cliente (PDF Produzione: "utente bloccato date certe condizioni").</summary>
    Task BloccaAsync(string id, string motivo);
    Task SbloccaAsync(string id);

    /// <summary>
    /// Blocca solo l'assistenza del cliente (riunione 2026-05-07: blocco assistenza
    /// distinto dal blocco generale). Effetto: niente nuovi ticket, niente interventi.
    /// </summary>
    Task BloccaAssistenzaAsync(string id, string motivo);
    Task SbloccaAssistenzaAsync(string id);

    /// <summary>
    /// Reset escalation: chiamato quando il cliente paga (riunione: "pagamento dovuto + tangente").
    /// Riporta a 0 il livello cumulativo e rimuove i blocchi.
    /// </summary>
    Task ResetEscalationAsync(string id);
}

public class ClientiService(ApplicationDbContext db, IAuditService audit) : IClientiService
{
    public Task<List<Cliente>> AllAsync() =>
        db.Clienti.AsNoTracking().OrderBy(c => c.RagSoc).ToListAsync();

    public Task<Cliente?> GetAsync(string id) =>
        db.Clienti.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);

    public async Task<string> CreateAsync(Cliente c)
    {
        if (string.IsNullOrEmpty(c.Id))
        {
            var existing = await db.Clienti.Select(x => x.Id).ToListAsync();
            int next = 1;
            while (existing.Contains($"c{next:D2}")) next++;
            c.Id = $"c{next:D2}";
        }
        if (string.IsNullOrEmpty(c.Codice)) c.Codice = c.Id;
        db.Clienti.Add(c);
        await db.SaveChangesAsync();
        await audit.LogAsync("CREATE", $"Creato cliente {c.Id} {c.RagSoc}");
        return c.Id;
    }

    public async Task UpdateAsync(Cliente c)
    {
        var existing = await db.Clienti.FindAsync(c.Id);
        if (existing is null) return;
        db.Entry(existing).CurrentValues.SetValues(c);
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Aggiornata anagrafica cliente {c.Id} {c.RagSoc}");
    }

    public async Task DeleteAsync(string id)
    {
        var c = await db.Clienti.FindAsync(id);
        if (c is null) return;
        db.Clienti.Remove(c);
        await db.SaveChangesAsync();
        await audit.LogAsync("DELETE", $"Eliminato cliente {id} {c.RagSoc}", "warn");
    }

    public async Task BloccaAsync(string id, string motivo)
    {
        var c = await db.Clienti.FindAsync(id);
        if (c is null) return;
        c.Bloccato = true;
        c.MotivoBlocco = motivo;
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Cliente {id} {c.RagSoc} BLOCCATO: {motivo}", "warn");
    }

    public async Task SbloccaAsync(string id)
    {
        var c = await db.Clienti.FindAsync(id);
        if (c is null) return;
        c.Bloccato = false;
        c.MotivoBlocco = null;
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Cliente {id} {c.RagSoc} sbloccato");
    }

    public async Task BloccaAssistenzaAsync(string id, string motivo)
    {
        var c = await db.Clienti.FindAsync(id);
        if (c is null) return;
        c.BloccatoAssistenza = true;
        c.MotivoBloccoAssistenza = motivo;
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Cliente {id} {c.RagSoc} BLOCCATO ASSISTENZA: {motivo}", "warn");
    }

    public async Task SbloccaAssistenzaAsync(string id)
    {
        var c = await db.Clienti.FindAsync(id);
        if (c is null) return;
        c.BloccatoAssistenza = false;
        c.MotivoBloccoAssistenza = null;
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Cliente {id} {c.RagSoc} sbloccato assistenza");
    }

    public async Task ResetEscalationAsync(string id)
    {
        var c = await db.Clienti.FindAsync(id);
        if (c is null) return;
        c.LivelloEscalationCorrente = 0;
        c.Bloccato = false;
        c.MotivoBlocco = null;
        c.BloccatoAssistenza = false;
        c.MotivoBloccoAssistenza = null;
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Cliente {id} {c.RagSoc} escalation azzerata (pagamento ricevuto)");
    }
}

public interface IImpiantiService
{
    Task<List<Impianto>> AllAsync();
    Task<Impianto?> GetAsync(string id);
    Task<Impianto?> ByLdkAsync(string ldk);
    Task<List<Impianto>> ByClienteAsync(string clienteId);
    Task<List<Impianto>> ByIdsAsync(IEnumerable<string> ids);
    Task<string> CreateAsync(Impianto i);
    Task UpdateAsync(Impianto i);
    Task DeleteAsync(string id);
    Task ToggleOnlineAsync(string id);
    /// <summary>Marca online + timestamp e azzera offline-da. Usato dal ricevimento heartbeat.</summary>
    Task SegnaOnlineAsync(string id);
    Task SegnaOfflineAsync(string id);
    Task ImpostaRichiestaAsync(string id, string tipo, bool valore);
    Task BloccaAsync(string id, string motivo);
    Task SbloccaAsync(string id);
}

public class ImpiantiService(ApplicationDbContext db, IAuditService audit) : IImpiantiService
{
    public Task<List<Impianto>> AllAsync() =>
        db.Impianti.AsNoTracking().OrderBy(i => i.Id).ToListAsync();

    public Task<Impianto?> GetAsync(string id) =>
        db.Impianti.AsNoTracking().FirstOrDefaultAsync(i => i.Id == id);

    public Task<Impianto?> ByLdkAsync(string ldk) =>
        db.Impianti.AsNoTracking().FirstOrDefaultAsync(i => i.Ldk == ldk);

    public Task<List<Impianto>> ByClienteAsync(string clienteId) =>
        db.Impianti.AsNoTracking().Where(i => i.ClienteId == clienteId).OrderBy(i => i.Id).ToListAsync();

    public Task<List<Impianto>> ByIdsAsync(IEnumerable<string> ids)
    {
        var arr = ids.ToArray();
        return db.Impianti.AsNoTracking().Where(i => arr.Contains(i.Id)).OrderBy(i => i.Id).ToListAsync();
    }

    public async Task<string> CreateAsync(Impianto i)
    {
        if (string.IsNullOrEmpty(i.Id))
        {
            var existing = await db.Impianti.Select(x => x.Id).ToListAsync();
            int n = 1;
            while (existing.Contains($"i{n:D3}")) n++;
            i.Id = $"i{n:D3}";
        }
        db.Impianti.Add(i);
        await db.SaveChangesAsync();
        await audit.LogAsync("CREATE", $"Creato nuovo impianto {i.Id} {i.Nome}");
        return i.Id;
    }

    public async Task UpdateAsync(Impianto i)
    {
        var ex = await db.Impianti.FindAsync(i.Id);
        if (ex is null) return;

        // Se cambio cliente → tutte le licenze associate vanno marcate come "ceduta".
        if (ex.ClienteId != i.ClienteId)
        {
            var licenseList = await db.Licenze.Where(l => l.ImpiantiCsv.Contains(i.Id)).ToListAsync();
            foreach (var l in licenseList.Where(l => l.Impianti.Contains(i.Id) && l.Stato != "ceduta"))
            {
                l.Stato = "ceduta";
                await audit.LogAsync("UPDATE", $"Licenza {l.Id} marcata CEDUTA per cambio cliente impianto {i.Id}", "warn");
            }
        }

        db.Entry(ex).CurrentValues.SetValues(i);
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Aggiornato impianto {i.Id} {i.Nome}");
    }

    public async Task DeleteAsync(string id)
    {
        var i = await db.Impianti.FindAsync(id);
        if (i is null) return;
        db.Impianti.Remove(i);
        await db.SaveChangesAsync();
        await audit.LogAsync("DELETE", $"Eliminato impianto {id} {i.Nome}", "warn");
    }

    public async Task ToggleOnlineAsync(string id)
    {
        var i = await db.Impianti.FindAsync(id);
        if (i is null) return;
        if (i.Online) await SegnaOfflineAsyncInternal(i); else await SegnaOnlineAsyncInternal(i);
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Impianto {id} ora {(i.Online ? "ONLINE" : "OFFLINE")}");
    }

    public async Task SegnaOnlineAsync(string id)
    {
        var i = await db.Impianti.FindAsync(id);
        if (i is null) return;
        await SegnaOnlineAsyncInternal(i);
        await db.SaveChangesAsync();
    }

    public async Task SegnaOfflineAsync(string id)
    {
        var i = await db.Impianti.FindAsync(id);
        if (i is null) return;
        await SegnaOfflineAsyncInternal(i);
        await db.SaveChangesAsync();
    }

    private static Task SegnaOnlineAsyncInternal(Impianto i)
    {
        if (!i.Online)
        {
            i.Online = true;
            i.OnlineDa = DateTime.UtcNow;
            i.OfflineDa = null;
        }
        i.HeartbeatSec = 0;
        return Task.CompletedTask;
    }

    private static Task SegnaOfflineAsyncInternal(Impianto i)
    {
        if (i.Online)
        {
            i.Online = false;
            i.OfflineDa = DateTime.UtcNow;
            i.OnlineDa = null;
            i.HeartbeatSec = null;
        }
        return Task.CompletedTask;
    }

    /// <summary>tipo: backup_locale | backup_speciale | disco_servizio | log | anomalie</summary>
    public async Task ImpostaRichiestaAsync(string id, string tipo, bool valore)
    {
        var i = await db.Impianti.FindAsync(id);
        if (i is null) return;
        switch (tipo)
        {
            case "backup_locale":   i.ReqBackupLocale   = valore; break;
            case "backup_speciale": i.ReqBackupSpeciale = valore; break;
            case "disco_servizio":  i.ReqDiscoServizio  = valore; break;
            case "log":             i.ReqLogCliente     = valore; break;
            case "anomalie":        i.ReqAnomalie       = valore; break;
            default: throw new ArgumentException($"Tipo richiesta sconosciuto: {tipo}", nameof(tipo));
        }
        await db.SaveChangesAsync();
        await audit.LogAsync("BACKUP_REQ", $"Impianto {id}: richiesta '{tipo}' = {valore} (one-shot al prossimo heartbeat)");
    }

    public async Task BloccaAsync(string id, string motivo)
    {
        var i = await db.Impianti.FindAsync(id);
        if (i is null) return;
        i.Bloccato = true;
        i.MotivoBlocco = motivo;
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Impianto {id} BLOCCATO: {motivo}", "warn");
    }

    public async Task SbloccaAsync(string id)
    {
        var i = await db.Impianti.FindAsync(id);
        if (i is null) return;
        i.Bloccato = false;
        i.MotivoBlocco = null;
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Impianto {id} sbloccato");
    }
}
