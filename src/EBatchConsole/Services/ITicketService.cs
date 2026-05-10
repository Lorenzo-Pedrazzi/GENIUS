using EBatchConsole.Data;
using EBatchConsole.Domain;
using Microsoft.EntityFrameworkCore;

namespace EBatchConsole.Services;

public interface ITicketService
{
    Task<List<Ticket>> AllAsync(string? stato = null, string? assegnatoA = null);
    Task<Ticket?> GetAsync(int id);

    /// <summary>
    /// Crea un ticket. Verifica obbligatoria che esista un contratto di assistenza
    /// attivo per cliente+impianto (riunione 2026-05-07 §5). Se manca, lancia
    /// <see cref="ContrattoMancanteException"/>.
    /// </summary>
    Task<int> CreateAsync(Ticket t, bool ignoraVerificaContratto = false);
    Task UpdateAsync(Ticket t);
    Task PrendiInCaricoAsync(int id, string operatore);
    Task CompletaAsync(int id, decimal oreUsate);

    /// <summary>Assegna il ticket. Solo Service Manager / Admin (policy "AssegnaTicket").</summary>
    Task AssegnaAsync(int id, string operatore, string assegnatoDa);
    Task DeleteAsync(int id);

    // ── Timer inizio/fine attività ──
    /// <summary>Avvia una sessione di lavoro (timer). Riunione: «Inizio attività, fine».</summary>
    Task<int> AvviaSessioneAsync(int ticketId, string tecnico, string tipo = "interno");
    /// <summary>Chiude la sessione: calcola ore, aggiorna OreUsate, opzionale invio al cartellino.</summary>
    Task ChiudiSessioneAsync(int sessioneId, string? descrizione = null);
    Task<List<TicketSessione>> SessioniAsync(int ticketId);
    Task<TicketSessione?> SessioneInCorsoAsync(int ticketId);
}

public class ContrattoMancanteException : InvalidOperationException
{
    public string ClienteId { get; }
    public string? ImpiantoId { get; }
    public ContrattoMancanteException(string clienteId, string? impiantoId)
        : base($"Nessun contratto di assistenza attivo per cliente {clienteId}" +
              (impiantoId is null ? "" : $", impianto {impiantoId}"))
    {
        ClienteId = clienteId;
        ImpiantoId = impiantoId;
    }
}

/// <summary>
/// Planner ticket Teleassist (cfr. PDF Produzione).
/// Stati: da_completare → in_corso → completato.
/// Le ore consuntive arrivano da gestionale esterno (qui esposto come campo OreUsate).
/// </summary>
public class TicketService(
    ApplicationDbContext db,
    IAuditService audit,
    IIntegrationStubsService integrations) : ITicketService
{
    public Task<List<Ticket>> AllAsync(string? stato = null, string? assegnatoA = null)
    {
        IQueryable<Ticket> q = db.Tickets.AsNoTracking();
        if (!string.IsNullOrEmpty(stato))     q = q.Where(t => t.Stato == stato);
        if (!string.IsNullOrEmpty(assegnatoA)) q = q.Where(t => t.AssegnatoA == assegnatoA);
        return q.OrderBy(t => t.Stato).ThenByDescending(t => t.Priorita).ThenByDescending(t => t.Ts).ToListAsync();
    }

    public Task<Ticket?> GetAsync(int id) =>
        db.Tickets.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);

    public async Task<int> CreateAsync(Ticket t, bool ignoraVerificaContratto = false)
    {
        // Verifica obbligatoria contratto attivo (riunione 2026-05-07 §5)
        if (!ignoraVerificaContratto && !string.IsNullOrEmpty(t.ClienteId))
        {
            // Cerca un contratto di assistenza attivo per il cliente sull'impianto specificato
            // (o su qualunque impianto del cliente se non specificato).
            var oggi = DateOnly.FromDateTime(DateTime.UtcNow);
            var contrattoAttivo = await db.Contratti
                .AsNoTracking()
                .Where(c => c.TipoCanonico == "assistenza" || c.TipoCanonico == "careplan")
                .Where(c => c.DataScadenza >= oggi)
                .Where(c => c.Stato == "attivo" || c.Stato == "in scadenza")
                .Where(c => string.IsNullOrEmpty(t.ImpiantoId) || c.ImpiantoId == t.ImpiantoId)
                .Where(c => c.Impianto != null && c.Impianto.ClienteId == t.ClienteId)
                .OrderByDescending(c => c.DataScadenza)
                .FirstOrDefaultAsync();

            if (contrattoAttivo is null)
                throw new ContrattoMancanteException(t.ClienteId, t.ImpiantoId);

            // Aggancia il riferimento contratto al ticket
            t.ContrattoId = contrattoAttivo.Id;
        }

        if (string.IsNullOrEmpty(t.Numero))
            t.Numero = $"T-{DateTime.UtcNow:yyyy}-{Random.Shared.Next(10000, 99999)}";
        if (t.Ts == default) t.Ts = DateTime.UtcNow;
        db.Tickets.Add(t);
        await db.SaveChangesAsync();
        await audit.LogAsync("CREATE", $"Ticket {t.Numero}: {t.Titolo} (contratto rif: {t.ContrattoId?.ToString() ?? "—"})");
        return t.Id;
    }

    public async Task UpdateAsync(Ticket t)
    {
        var ex = await db.Tickets.FindAsync(t.Id);
        if (ex is null) return;
        db.Entry(ex).CurrentValues.SetValues(t);
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Ticket {t.Numero} aggiornato (stato: {t.Stato})");
    }

    public async Task PrendiInCaricoAsync(int id, string operatore)
    {
        var t = await db.Tickets.FindAsync(id);
        if (t is null) return;
        t.Stato = "in_corso";
        t.AssegnatoA ??= operatore;
        t.PresoInCarico = DateTime.UtcNow;
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Ticket {t.Numero} preso in carico da {operatore}");
    }

    public async Task CompletaAsync(int id, decimal oreUsate)
    {
        var t = await db.Tickets.FindAsync(id);
        if (t is null) return;
        t.Stato = "completato";
        t.OreUsate = oreUsate;
        t.Completato = DateTime.UtcNow;
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Ticket {t.Numero} completato ({oreUsate}h)");
    }

    public async Task AssegnaAsync(int id, string operatore, string assegnatoDa)
    {
        var t = await db.Tickets.FindAsync(id);
        if (t is null) return;
        t.AssegnatoA = operatore;
        t.AssegnatoDa = assegnatoDa;
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Ticket {t.Numero} assegnato a {operatore} (da Service Manager {assegnatoDa})");
    }

    public async Task DeleteAsync(int id)
    {
        var t = await db.Tickets.FindAsync(id);
        if (t is null) return;
        db.Tickets.Remove(t);
        await db.SaveChangesAsync();
        await audit.LogAsync("DELETE", $"Ticket {t.Numero} eliminato", "warn");
    }

    public async Task<int> AvviaSessioneAsync(int ticketId, string tecnico, string tipo = "interno")
    {
        var t = await db.Tickets.FindAsync(ticketId);
        if (t is null) return 0;

        // Chiudi eventuale sessione aperta dello stesso tecnico su questo ticket
        var aperta = await db.TicketSessioni
            .Where(s => s.TicketId == ticketId && s.Tecnico == tecnico && s.Fine == null)
            .FirstOrDefaultAsync();
        if (aperta is not null)
        {
            aperta.Fine = DateTime.UtcNow;
            aperta.Ore = (decimal)((aperta.Fine.Value - aperta.Inizio).TotalHours);
        }

        var s = new TicketSessione
        {
            TicketId = ticketId,
            Tecnico = tecnico,
            Tipo = tipo,
            Inizio = DateTime.UtcNow,
        };
        db.TicketSessioni.Add(s);

        // Sincronizza stato ticket
        if (t.Stato == "da_completare") t.Stato = "in_corso";
        if (t.PresoInCarico is null) t.PresoInCarico = DateTime.UtcNow;
        if (string.IsNullOrEmpty(t.AssegnatoA)) t.AssegnatoA = tecnico;
        t.TimerInCorso = true;
        t.TimerInizio = s.Inizio;

        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", $"Ticket {t.Numero}: timer avviato da {tecnico} ({tipo})");
        return s.Id;
    }

    public async Task ChiudiSessioneAsync(int sessioneId, string? descrizione = null)
    {
        var s = await db.TicketSessioni.FindAsync(sessioneId);
        if (s is null || s.Fine is not null) return;
        s.Fine = DateTime.UtcNow;
        s.Ore = Math.Round((decimal)((s.Fine.Value - s.Inizio).TotalHours), 2);
        if (!string.IsNullOrWhiteSpace(descrizione)) s.Descrizione = descrizione;

        // Aggiorna ore consuntive sul ticket
        var t = await db.Tickets.FindAsync(s.TicketId);
        if (t is not null)
        {
            var totale = await db.TicketSessioni
                .Where(x => x.TicketId == t.Id && x.Ore != null)
                .SumAsync(x => x.Ore!.Value);
            t.OreUsate = totale;
            // Se non ci sono altre sessioni aperte, spegni il flag timer
            var altreAperte = await db.TicketSessioni
                .AnyAsync(x => x.TicketId == t.Id && x.Fine == null && x.Id != s.Id);
            if (!altreAperte)
            {
                t.TimerInCorso = false;
                t.TimerInizio = null;
            }
        }

        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE",
            $"Ticket {t?.Numero ?? "?"}: sessione {s.Tecnico} chiusa ({s.Ore:N2}h)");

        // Output ore al sistema cartellino esterno (best-effort, stub se non configurato)
        if (s.Ore is not null && t is not null)
        {
            try
            {
                var dto = new OreCartellinoDto(
                    Dipendente: s.Tecnico,
                    CommessaContratto: t.ContrattoId?.ToString() ?? "",
                    ImpiantoId: t.ImpiantoId ?? "",
                    Giorno: DateOnly.FromDateTime(s.Inizio),
                    Inizio: s.Inizio,
                    Fine: s.Fine.Value,
                    Ore: s.Ore.Value,
                    TicketId: t.Id,
                    Tipo: s.Tipo,
                    Descrizione: s.Descrizione ?? t.Titolo);
                if (await integrations.InviaOreCartellinoAsync(dto))
                {
                    s.InviataCartellino = true;
                    await db.SaveChangesAsync();
                }
            }
            catch { /* best-effort, non blocca */ }
        }
    }

    public Task<List<TicketSessione>> SessioniAsync(int ticketId) =>
        db.TicketSessioni.AsNoTracking()
            .Where(s => s.TicketId == ticketId)
            .OrderByDescending(s => s.Inizio)
            .ToListAsync();

    public Task<TicketSessione?> SessioneInCorsoAsync(int ticketId) =>
        db.TicketSessioni.AsNoTracking()
            .Where(s => s.TicketId == ticketId && s.Fine == null)
            .OrderByDescending(s => s.Inizio)
            .FirstOrDefaultAsync();
}
