using EBatchConsole.Data;
using EBatchConsole.Domain;
using Microsoft.EntityFrameworkCore;

namespace EBatchConsole.Services;

/// <summary>
/// Pagine personali dell'utente (note Notion-style con cartelle, file, link interni).
/// Ogni metodo richiede l'<paramref name="ownerId"/> per garantire isolamento per utente.
/// </summary>
public interface IPagineService
{
    Task<List<Pagina>> AllByOwnerAsync(string ownerId);
    Task<Pagina?> GetAsync(int id, string ownerId);
    Task<int> CreateAsync(Pagina p);
    Task RinominaAsync(int id, string ownerId, string titolo, string icona);
    Task SetContentAsync(int id, string ownerId, string contentJson);
    Task SpostaAsync(int id, string ownerId, int? parentId, int ordine);
    Task DeleteAsync(int id, string ownerId);

    /// <summary>Ricerca su tutte le entità linkabili dal slash-menu (mention).
    /// Se <paramref name="tipo"/> è specificato (es. "licenza"), restituisce SOLO quel tipo
    /// e accetta query vuota (= elenca i primi N di quel tipo).</summary>
    Task<List<RefSearchHit>> SearchRefsAsync(string ownerId, string query, int take = 12, string? tipo = null);
}

/// <summary>Risultato di ricerca per il "@" / slash-menu Tiptap. Tipi supportati come da PDF.</summary>
public record RefSearchHit(string Tipo, string Id, string Titolo, string Sottotitolo, string Url);

public class PagineService(
    ApplicationDbContext db,
    IAuditService audit) : IPagineService
{
    public Task<List<Pagina>> AllByOwnerAsync(string ownerId) =>
        db.Pagine.AsNoTracking()
            .Where(p => p.OwnerId == ownerId)
            .OrderBy(p => p.ParentId).ThenBy(p => p.Ordine).ThenBy(p => p.Id)
            .ToListAsync();

    public Task<Pagina?> GetAsync(int id, string ownerId) =>
        db.Pagine.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == ownerId);

    public async Task<int> CreateAsync(Pagina p)
    {
        if (string.IsNullOrEmpty(p.OwnerId)) throw new ArgumentException("OwnerId obbligatorio");
        p.CreatoIl = DateTime.UtcNow;
        p.ModificatoIl = p.CreatoIl;
        if (p.Ordine == 0)
        {
            var maxOrd = await db.Pagine
                .Where(x => x.OwnerId == p.OwnerId && x.ParentId == p.ParentId)
                .Select(x => (int?)x.Ordine).MaxAsync() ?? 0;
            p.Ordine = maxOrd + 1;
        }
        if (string.IsNullOrEmpty(p.Titolo)) p.Titolo = "Senza titolo";
        if (string.IsNullOrEmpty(p.Icona)) p.Icona = p.IsCartella ? "📁" : "📄";
        db.Pagine.Add(p);
        await db.SaveChangesAsync();
        await audit.LogAsync("CREATE", $"Pagina personale {p.Id} «{p.Titolo}» ({p.OwnerId})");
        return p.Id;
    }

    public async Task RinominaAsync(int id, string ownerId, string titolo, string icona)
    {
        var p = await db.Pagine.FirstOrDefaultAsync(x => x.Id == id && x.OwnerId == ownerId);
        if (p is null) return;
        p.Titolo = string.IsNullOrWhiteSpace(titolo) ? "Senza titolo" : titolo.Trim();
        if (!string.IsNullOrWhiteSpace(icona)) p.Icona = icona.Trim();
        p.ModificatoIl = DateTime.UtcNow;
        await db.SaveChangesAsync();
    }

    public async Task SetContentAsync(int id, string ownerId, string contentJson)
    {
        var p = await db.Pagine.FirstOrDefaultAsync(x => x.Id == id && x.OwnerId == ownerId);
        if (p is null) return;
        p.ContentJson = contentJson;
        p.ModificatoIl = DateTime.UtcNow;
        await db.SaveChangesAsync();
    }

    public async Task SpostaAsync(int id, string ownerId, int? parentId, int ordine)
    {
        var p = await db.Pagine.FirstOrDefaultAsync(x => x.Id == id && x.OwnerId == ownerId);
        if (p is null) return;
        p.ParentId = parentId;
        p.Ordine = ordine;
        p.ModificatoIl = DateTime.UtcNow;
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id, string ownerId)
    {
        var p = await db.Pagine.FirstOrDefaultAsync(x => x.Id == id && x.OwnerId == ownerId);
        if (p is null) return;
        db.Pagine.Remove(p);
        await db.SaveChangesAsync();
        await audit.LogAsync("DELETE", $"Pagina personale {id} «{p.Titolo}» ({ownerId})", "warn");
    }

    public async Task<List<RefSearchHit>> SearchRefsAsync(string ownerId, string query, int take = 12, string? tipo = null)
    {
        // tipoFiltro=null → tutti i tipi. Query vuota OK (= elenco i primi N di ogni tipo).
        var tipoFiltro = string.IsNullOrEmpty(tipo) || tipo == "tutti" ? null : tipo;
        var q = (query ?? "").Trim();
        var hasQ = !string.IsNullOrEmpty(q);
        var result = new List<RefSearchHit>();

        // Licenze (LDK + tipo + cliente).
        if (tipoFiltro is null || tipoFiltro == "licenza")
        {
            var lic = await db.Licenze.AsNoTracking()
                .Where(l => !hasQ
                         || EF.Functions.ILike(l.Ldk, $"%{q}%")
                         || EF.Functions.ILike(l.Tipo, $"%{q}%")
                         || EF.Functions.ILike(l.Id, $"%{q}%"))
                .Take(take).ToListAsync();
            result.AddRange(lic.Select(l => new RefSearchHit("licenza", l.Id,
                $"Licenza {l.Id}", $"{l.Ldk} · {l.Tipo}", $"/dashboard?lic={l.Id}")));
        }

        // Clienti.
        if (tipoFiltro is null || tipoFiltro == "cliente")
        {
            var cli = await db.Clienti.AsNoTracking()
                .Where(c => !hasQ
                         || EF.Functions.ILike(c.RagSoc, $"%{q}%")
                         || EF.Functions.ILike(c.Codice, $"%{q}%")
                         || EF.Functions.ILike(c.Id, $"%{q}%"))
                .Take(take).ToListAsync();
            result.AddRange(cli.Select(c => new RefSearchHit("cliente", c.Id,
                c.RagSoc, $"{c.Codice} · {c.Citta}", $"/dashboard?cli={c.Id}")));
        }

        // Impianti.
        if (tipoFiltro is null || tipoFiltro == "impianto")
        {
            var imp = await db.Impianti.AsNoTracking()
                .Where(i => !hasQ
                         || EF.Functions.ILike(i.Nome, $"%{q}%")
                         || EF.Functions.ILike(i.Id, $"%{q}%")
                         || (i.Ldk != null && EF.Functions.ILike(i.Ldk, $"%{q}%")))
                .Take(take).ToListAsync();
            result.AddRange(imp.Select(i => new RefSearchHit("impianto", i.Id,
                i.Nome, $"{i.Id} · {i.PlcTipo}", $"/dashboard?imp={i.Id}")));
        }

        // Contratti (per Slug e Tipo).
        if (tipoFiltro is null || tipoFiltro == "contratto")
        {
            var ctr = await db.Contratti.AsNoTracking()
                .Where(c => !hasQ
                         || EF.Functions.ILike(c.Slug, $"%{q}%")
                         || EF.Functions.ILike(c.Tipo, $"%{q}%"))
                .Take(take).ToListAsync();
            result.AddRange(ctr.Select(c => new RefSearchHit("contratto", c.Id.ToString(),
                $"Contratto {c.TipoCanonico} · {c.ImpiantoId}", $"{c.Slug} · scad. {c.DataScadenza:yyyy-MM-dd}",
                $"/dashboard?imp={c.ImpiantoId}")));
        }

        // Ordini.
        if (tipoFiltro is null || tipoFiltro == "ordine")
        {
            var ord = await db.Ordini.AsNoTracking()
                .Where(o => !hasQ
                         || EF.Functions.ILike(o.NumeroCommessa, $"%{q}%")
                         || EF.Functions.ILike(o.Descrizione, $"%{q}%"))
                .Take(take).ToListAsync();
            result.AddRange(ord.Select(o => new RefSearchHit("ordine", o.Id.ToString(),
                $"Ordine {o.NumeroCommessa}", o.Descrizione, $"/admin/ordini#{o.Id}")));
        }

        // Ticket.
        if (tipoFiltro is null || tipoFiltro == "ticket")
        {
            var tk = await db.Tickets.AsNoTracking()
                .Where(t => !hasQ
                         || EF.Functions.ILike(t.Numero, $"%{q}%")
                         || EF.Functions.ILike(t.Titolo, $"%{q}%"))
                .Take(take).ToListAsync();
            result.AddRange(tk.Select(t => new RefSearchHit("ticket", t.Id.ToString(),
                $"Ticket {t.Numero}", t.Titolo, $"/planner#{t.Id}")));
        }

        // Anomalie.
        if (tipoFiltro is null || tipoFiltro == "anomalia")
        {
            var an = await db.Anomalie.AsNoTracking()
                .Where(a => !hasQ
                         || EF.Functions.ILike(a.Codice, $"%{q}%")
                         || EF.Functions.ILike(a.Descrizione, $"%{q}%"))
                .Take(take).ToListAsync();
            result.AddRange(an.Select(a => new RefSearchHit("anomalia", a.Id.ToString(),
                $"Anomalia {a.Codice}", a.Descrizione, $"/anomalie#{a.Id}")));
        }

        // CarePlan.
        if (tipoFiltro is null || tipoFiltro == "careplan")
        {
            var cp = await db.CarePlans.AsNoTracking()
                .Where(c => !hasQ
                         || EF.Functions.ILike(c.NumeroContratto, $"%{q}%")
                         || EF.Functions.ILike(c.ImpiantoId, $"%{q}%"))
                .Take(take).ToListAsync();
            result.AddRange(cp.Select(c => new RefSearchHit("careplan", c.Id.ToString(),
                $"CPP {c.NumeroContratto}", $"{c.Livello} · Opz {c.Opzione} · {c.ImpiantoId}",
                $"/careplan/{c.ImpiantoId}")));
        }

        // Backup.
        if (tipoFiltro is null || tipoFiltro == "backup")
        {
            var bk = await db.Backup.AsNoTracking()
                .Where(b => !hasQ
                         || EF.Functions.ILike(b.ImpiantoId, $"%{q}%")
                         || EF.Functions.ILike(b.Esito, $"%{q}%"))
                .Take(take).ToListAsync();
            result.AddRange(bk.Select(b => new RefSearchHit("backup", b.Id.ToString(),
                $"Backup · {b.ImpiantoId}", $"{b.Esito} · {b.Data:yyyy-MM-dd}",
                $"/dashboard?imp={b.ImpiantoId}")));
        }

        // File allegati.
        if (tipoFiltro is null || tipoFiltro == "file")
        {
            var fa = await db.Files.AsNoTracking()
                .Where(f => !hasQ || EF.Functions.ILike(f.Nome, $"%{q}%"))
                .Take(take).ToListAsync();
            result.AddRange(fa.Select(f => new RefSearchHit("file", f.Id.ToString(),
                f.Nome, $"{f.Tipo} · {f.ImpiantoId}", $"/files/{f.Id}")));
        }

        // Utenti (visibili solo agli interni).
        if (tipoFiltro is null || tipoFiltro == "utente")
        {
            var us = await db.Users.AsNoTracking()
                .Where(u => !hasQ
                         || (u.Email != null && EF.Functions.ILike(u.Email, $"%{q}%"))
                         || (u.UserName != null && EF.Functions.ILike(u.UserName, $"%{q}%")))
                .Take(take).ToListAsync();
            result.AddRange(us.Select(u => new RefSearchHit("utente", u.Id,
                u.UserName ?? u.Email ?? u.Id, u.Email ?? "", $"/utenti#{u.Id}")));
        }

        return result.OrderBy(r => r.Titolo, StringComparer.OrdinalIgnoreCase).Take(take).ToList();
    }
}
