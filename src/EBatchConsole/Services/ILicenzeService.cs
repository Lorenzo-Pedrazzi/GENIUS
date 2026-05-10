using EBatchConsole.Data;
using EBatchConsole.Domain;
using Microsoft.EntityFrameworkCore;

namespace EBatchConsole.Services;

public interface ILicenzeService
{
    Task<List<Licenza>> AllAsync();
    Task<List<Licenza>> ByClienteAsync(string clienteId);
    Task<List<Licenza>> ByImpiantoAsync(string impiantoId);
    Task<Licenza?> GetAsync(string id);
    Task<Licenza?> ByLdkAsync(string ldk);
    Task<string> CreateAsync(Licenza l);
    Task UpdateAsync(Licenza l);
    Task DeleteAsync(string id);
    Task<int> RinnovaAsync(string id, int mesi);
    /// <summary>
    /// Rinnovo cumulativo di N licenze in una sola operazione.
    /// Spec PDF Produzione (azioni da intraprendere): "rinnovo licenze dove ci siano molti impianti (esempio, 100 o più)".
    /// Le licenze in stato "ceduta" o non trovate vengono saltate. Restituisce le statistiche dell'operazione.
    /// </summary>
    Task<BulkRinnovoResult> BulkRinnovaAsync(IEnumerable<string> ids, int mesi);
    /// <summary>Marca la licenza come ceduta (cessione impianto/cliente — PDF Produzione).</summary>
    Task CediAsync(string id, string motivo);
}

public record BulkRinnovoResult(int Rinnovate, int Saltate, int NonTrovate, List<string> IdsSaltati);

public class LicenzeService(ApplicationDbContext db, IAuditService audit, ILdkService ldk) : ILicenzeService
{
    public Task<List<Licenza>> AllAsync() =>
        db.Licenze.AsNoTracking().OrderBy(l => l.Id).ToListAsync();

    public Task<List<Licenza>> ByClienteAsync(string clienteId) =>
        db.Licenze.AsNoTracking().Where(l => l.ClienteId == clienteId).OrderBy(l => l.Id).ToListAsync();

    public async Task<List<Licenza>> ByImpiantoAsync(string impiantoId)
    {
        var all = await db.Licenze.AsNoTracking().ToListAsync();
        return all.Where(l => l.Impianti.Contains(impiantoId)).OrderBy(l => l.Id).ToList();
    }

    public Task<Licenza?> GetAsync(string id) =>
        db.Licenze.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id);

    public Task<Licenza?> ByLdkAsync(string ldkVal) =>
        db.Licenze.AsNoTracking().FirstOrDefaultAsync(l => l.Ldk == ldkVal);

    public async Task<string> CreateAsync(Licenza l)
    {
        if (string.IsNullOrEmpty(l.Id))
        {
            var existing = await db.Licenze.Select(x => x.Id).ToListAsync();
            int n = 1;
            while (existing.Contains($"L{n:D3}")) n++;
            l.Id = $"L{n:D3}";
        }
        if (string.IsNullOrEmpty(l.Ldk))
            l.Ldk = ldk.Genera(l.ClienteId, l.Impianti.FirstOrDefault() ?? "");

        l.ClienteSnapshotId = l.ClienteId;
        l.ImpiantoSnapshotId = l.Impianti.FirstOrDefault();

        db.Licenze.Add(l);
        await db.SaveChangesAsync();
        await audit.LogAsync("CREATE", $"Creata licenza {l.Id} LDK={l.Ldk} cliente={l.ClienteId}");
        return l.Id;
    }

    public async Task UpdateAsync(Licenza l)
    {
        var ex = await db.Licenze.FindAsync(l.Id);
        if (ex is null) return;

        // Detection cessione: cambio cliente o cambio impianto principale.
        var nuovoImpiantoPrimario = l.Impianti.FirstOrDefault();
        bool ceduta = (ex.ClienteSnapshotId is not null && ex.ClienteSnapshotId != l.ClienteId)
                   || (ex.ImpiantoSnapshotId is not null && nuovoImpiantoPrimario is not null
                        && ex.ImpiantoSnapshotId != nuovoImpiantoPrimario);

        db.Entry(ex).CurrentValues.SetValues(l);
        if (ceduta)
        {
            ex.Stato = "ceduta";
            await audit.LogAsync("UPDATE",
                $"Licenza {l.Id} (LDK {l.Ldk}) marcata CEDUTA: cliente/impianto cambiato",
                "warn");
        }
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Aggiornata licenza {l.Id}");
    }

    public async Task DeleteAsync(string id)
    {
        var l = await db.Licenze.FindAsync(id);
        if (l is null) return;
        db.Licenze.Remove(l);
        await db.SaveChangesAsync();
        await audit.LogAsync("DELETE", $"Eliminata licenza {id}", "warn");
    }

    public async Task<int> RinnovaAsync(string id, int mesi)
    {
        var l = await db.Licenze.FindAsync(id);
        if (l is null) return 0;
        l.DataScadenza = l.DataScadenza.AddMonths(mesi);
        l.Stato = "attiva";
        await db.SaveChangesAsync();
        await audit.LogAsync("CONTRACT", $"Rinnovata licenza {id} di {mesi} mesi (nuova scad. {l.DataScadenza:yyyy-MM-dd})");
        return mesi;
    }

    public async Task<BulkRinnovoResult> BulkRinnovaAsync(IEnumerable<string> ids, int mesi)
    {
        var arr = ids?.Distinct().ToArray() ?? Array.Empty<string>();
        if (arr.Length == 0 || mesi <= 0)
            return new BulkRinnovoResult(0, 0, 0, new List<string>());

        var lics = await db.Licenze.Where(l => arr.Contains(l.Id)).ToListAsync();
        var trovati = lics.Select(l => l.Id).ToHashSet();
        var nonTrovate = arr.Length - trovati.Count;
        var saltati = new List<string>();
        int rinnovate = 0;

        foreach (var l in lics)
        {
            if (l.Stato == "ceduta")
            {
                saltati.Add(l.Id);
                continue;
            }
            l.DataScadenza = l.DataScadenza.AddMonths(mesi);
            l.Stato = "attiva";
            rinnovate++;
        }

        await db.SaveChangesAsync();
        await audit.LogAsync("CONTRACT",
            $"Bulk rinnovo: {rinnovate} licenze rinnovate +{mesi}m, {saltati.Count} cedute saltate, {nonTrovate} non trovate");
        return new BulkRinnovoResult(rinnovate, saltati.Count, nonTrovate, saltati);
    }

    public async Task CediAsync(string id, string motivo)
    {
        var l = await db.Licenze.FindAsync(id);
        if (l is null) return;
        l.Stato = "ceduta";
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Licenza {id} (LDK {l.Ldk}) CEDUTA: {motivo}", "warn");
    }
}

public interface IContrattiService
{
    Task<List<Contratto>> ByImpiantoAsync(string impiantoId);
    Task<Contratto?> GetAsync(int id);
    Task<int> CreateAsync(Contratto c);
    Task UpdateAsync(Contratto c);
    Task DeleteAsync(int id);

    /// <summary>
    /// Registra un sollecito al livello specificato (1-5) e aggiorna il livello
    /// di escalation cumulativo del cliente. Al raggiungimento del rosso (4) o
    /// nero (5) attiva il blocco operativo del cliente (PDF Riunione §4).
    /// </summary>
    Task<int> RegistraSollecitoAsync(int contrattoId, int livello = 1,
        string causale = "scadenza_contratto", decimal? importoDovuto = null,
        string? note = null);
    Task RegistraPagamentoAsync(int contrattoId);
    Task ScalaOreAssistenzaAsync(int contrattoId, decimal ore);
}

public class ContrattiService(ApplicationDbContext db, IAuditService audit) : IContrattiService
{
    public Task<List<Contratto>> ByImpiantoAsync(string impiantoId) =>
        db.Contratti.AsNoTracking().Where(c => c.ImpiantoId == impiantoId).OrderBy(c => c.Slug).ToListAsync();

    public Task<Contratto?> GetAsync(int id) =>
        db.Contratti.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);

    public async Task<int> CreateAsync(Contratto c)
    {
        db.Contratti.Add(c);
        await db.SaveChangesAsync();
        await audit.LogAsync("CONTRACT", $"Creato contratto {c.TipoCanonico} per impianto {c.ImpiantoId}");
        return c.Id;
    }

    public async Task UpdateAsync(Contratto c)
    {
        var ex = await db.Contratti.FindAsync(c.Id);
        if (ex is null) return;
        db.Entry(ex).CurrentValues.SetValues(c);
        await db.SaveChangesAsync();
        await audit.LogAsync("CONTRACT", $"Aggiornato contratto {c.Id} ({c.TipoCanonico})");
    }

    public async Task DeleteAsync(int id)
    {
        var c = await db.Contratti.FindAsync(id);
        if (c is null) return;
        db.Contratti.Remove(c);
        await db.SaveChangesAsync();
        await audit.LogAsync("DELETE", $"Eliminato contratto {id}", "warn");
    }

    public async Task<int> RegistraSollecitoAsync(int contrattoId, int livello = 1,
        string causale = "scadenza_contratto", decimal? importoDovuto = null,
        string? note = null)
    {
        if (livello < 1) livello = 1;
        if (livello > 5) livello = 5;

        var c = await db.Contratti.FindAsync(contrattoId);
        if (c is null) return 0;
        c.Solleciti++;

        // Recupera clienteId via impianto
        var imp = await db.Impianti.FindAsync(c.ImpiantoId);
        var clienteId = imp?.ClienteId ?? "";

        // Tangente al livello "nero": penale fissa 10% dell'importo dovuto, default 100 €
        decimal? tangente = null;
        if (livello == 5)
            tangente = importoDovuto.HasValue ? Math.Max(100m, importoDovuto.Value * 0.10m) : 100m;

        bool bloccoAttivato = livello >= 4;

        db.Solleciti.Add(new Sollecito
        {
            ImpiantoId = c.ImpiantoId,
            ContrattoSlug = c.Slug,
            ClienteId = clienteId,
            Data = DateOnly.FromDateTime(DateTime.UtcNow),
            Oggetto = OggettoPerLivello(livello),
            Mittente = "amministrazione@elettrondata.it",
            Stato = "inviato",
            LivelloEscalation = livello,
            Causale = causale,
            ImportoDovuto = importoDovuto,
            TangenteSblocco = tangente,
            BloccoAttivato = bloccoAttivato,
            Note = note,
        });

        // Aggiorna livello escalation cumulativo cliente (max fra correnti + nuovo)
        if (!string.IsNullOrEmpty(clienteId))
        {
            var cliente = await db.Clienti.FindAsync(clienteId);
            if (cliente is not null && cliente.LivelloEscalationCorrente < livello)
                cliente.LivelloEscalationCorrente = livello;
            // Al rosso (4) il cliente viene bloccato sull'assistenza.
            // Al nero (5) blocco totale (con AD coinvolto).
            if (cliente is not null && livello >= 4 && !cliente.BloccatoAssistenza)
            {
                cliente.BloccatoAssistenza = true;
                cliente.MotivoBloccoAssistenza = $"Escalation sollecito livello {EtichettaLivello(livello)}";
            }
            if (cliente is not null && livello == 5 && !cliente.Bloccato)
            {
                cliente.Bloccato = true;
                cliente.MotivoBlocco = "Sollecito al livello NERO — coinvolto Amministratore Delegato";
            }
        }

        await db.SaveChangesAsync();
        await audit.LogAsync("MAIL_SEND",
            $"Sollecito contratto {contrattoId} livello {EtichettaLivello(livello)} (causale: {causale})",
            livello >= 4 ? "warn" : "info");
        return c.Solleciti;
    }

    private static string OggettoPerLivello(int livello) => livello switch
    {
        1 => "Promemoria scadenza/pagamento",
        2 => "Sollecito formale di pagamento",
        3 => "Ultimo avviso prima del blocco",
        4 => "Avviso di blocco operativo",
        5 => "Comunicazione AD: insoluto critico",
        _ => "Sollecito",
    };

    private static string EtichettaLivello(int livello) => livello switch
    {
        1 => "GIALLO BIANCO",
        2 => "GIALLO ARANCIO",
        3 => "GIALLO AZZURRO",
        4 => "ROSSO",
        5 => "NERO",
        _ => "—",
    };

    public async Task RegistraPagamentoAsync(int contrattoId)
    {
        var c = await db.Contratti.FindAsync(contrattoId);
        if (c is null) return;
        c.Pagato = true;
        c.Stato = "attivo";
        await db.SaveChangesAsync();
        await audit.LogAsync("CONTRACT", $"Registrato pagamento su contratto {contrattoId} ({c.TipoCanonico})");
    }

    public async Task ScalaOreAssistenzaAsync(int contrattoId, decimal ore)
    {
        var c = await db.Contratti.FindAsync(contrattoId);
        if (c is null || c.TipoCanonico != "assistenza") return;
        c.OreAssistenzaResidue = (int)Math.Max(0, (c.OreAssistenzaResidue ?? 0) - (int)Math.Ceiling(ore));
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Scalate {ore}h da contratto assistenza {contrattoId} (residue: {c.OreAssistenzaResidue})");
    }
}
