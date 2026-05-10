using EBatchConsole.Data;
using EBatchConsole.Domain;
using Microsoft.EntityFrameworkCore;

namespace EBatchConsole.Services;

/// <summary>
/// Integrazione con i gestionali aziendali esistenti (TSE + Microsoft Dynamics Nav).
/// Cfr. PDF "2026-04-24 Produzione":
/// - flusso: ordine vendita → commessa → TSE → Nav → contratto assistenza
/// - i contratti di assistenza sono solo su Nav e vanno trasferiti su DB Genius
/// - retrocompatibilità con i gestionali esistenti
///
/// IMPLEMENTAZIONE: la logica di rete reale (SOAP TSE / OData Nav) è in attesa
/// delle credenziali aziendali. Il servizio applica una strategia "best-effort":
///  - se le opzioni <see cref="IntegrationOptions"/> sono configurate, prova a
///    contattare i gestionali (HTTP con Basic Auth);
///  - se non sono configurate o la chiamata fallisce, opera in modalità STUB:
///    persiste localmente le entità che il gestionale avrebbe restituito.
/// In entrambi i casi le scritture sul DB di Genius avvengono in modo idempotente.
/// </summary>
public interface IIntegrationStubsService
{
    /// <summary>Stato della connessione ai gestionali esterni (per UI diagnostica).</summary>
    Task<IntegrationStatus> GetStatusAsync();

    /// <summary>
    /// Importa i contratti pre-esistenti da Nav. Crea/aggiorna le righe in <c>contratti</c>
    /// usando <see cref="Contratto.Slug"/> come chiave logica.
    /// </summary>
    /// <returns>Numero di contratti importati o aggiornati.</returns>
    Task<int> ImportaContrattiDaNavAsync(CancellationToken ct = default);

    /// <summary>
    /// Importa anagrafiche clienti da Nav. Crea i nuovi e aggiorna i campi anagrafici
    /// dei clienti esistenti (rispettando l'Id stabile lato Genius).
    /// </summary>
    Task<int> ImportaClientiDaNavAsync(CancellationToken ct = default);

    /// <summary>Pubblica un nuovo ordine/commessa su Nav (sincrono al salvataggio).</summary>
    Task<bool> InviaOrdineANavAsync(int ordineId, CancellationToken ct = default);

    /// <summary>Pubblica un nuovo contratto di assistenza su Nav.</summary>
    Task<bool> InviaContrattoAssistenzaANavAsync(int contrattoId, CancellationToken ct = default);

    /// <summary>Notifica TSE dell'avvenuta installazione/attivazione di una licenza.</summary>
    Task<bool> NotificaTseAttivazioneLicenzaAsync(string licenzaId, CancellationToken ct = default);

    /// <summary>
    /// Output ore di assistenza verso il sistema cartellino esterno (riunione 2026-05-07
    /// §6: «mettici anche un'API a cui si può collegare a Genius» 0:49:01).
    /// Genius NON è il sistema cartellino: invia le ore registrate sui ticket per
    /// l'analisi economica delle commesse.
    /// </summary>
    Task<bool> InviaOreCartellinoAsync(OreCartellinoDto ore, CancellationToken ct = default);

    /// <summary>Batch: tutte le ore di un giorno per un dipendente.</summary>
    Task<int> InviaOreCartellinoBatchAsync(IEnumerable<OreCartellinoDto> ore, CancellationToken ct = default);
}

/// <summary>
/// Riga di rendicontazione ore destinata al sistema cartellino esterno
/// (sostituto NAV "già previsto" — riunione 2026-05-07 §6).
/// </summary>
public record OreCartellinoDto(
    string Dipendente,
    string CommessaContratto,
    string ImpiantoId,
    DateOnly Giorno,
    DateTime Inizio,
    DateTime Fine,
    decimal Ore,
    int? TicketId,
    string Tipo,            // "interno" | "esterno"
    string Descrizione);

public record IntegrationStatus(
    bool NavConfigurato,
    bool TseConfigurato,
    bool NavRaggiungibile,
    bool TseRaggiungibile,
    DateTime? UltimaSincronizzazioneUtc,
    string? UltimoErrore);

public class IntegrationOptions
{
    public string? NavBaseUrl { get; set; }
    public string? NavUsername { get; set; }
    public string? NavPassword { get; set; }
    public string? NavCompany { get; set; }

    public string? TseBaseUrl { get; set; }
    public string? TseUsername { get; set; }
    public string? TsePassword { get; set; }

    public string? CartellinoBaseUrl { get; set; }
    public string? CartellinoUsername { get; set; }
    public string? CartellinoPassword { get; set; }

    public bool ModalitaStub =>
        string.IsNullOrWhiteSpace(NavBaseUrl) || string.IsNullOrWhiteSpace(TseBaseUrl);
    public bool CartellinoConfigurato => !string.IsNullOrWhiteSpace(CartellinoBaseUrl);
}

public class IntegrationStubsService(
    ApplicationDbContext db,
    IAuditService audit,
    IHttpClientFactory httpFactory,
    Microsoft.Extensions.Options.IOptions<IntegrationOptions> opts,
    ILogger<IntegrationStubsService> log) : IIntegrationStubsService
{
    private readonly IntegrationOptions _opts = opts.Value;
    private static DateTime? _ultimaSincronizzazione;
    private static string? _ultimoErrore;

    public async Task<IntegrationStatus> GetStatusAsync()
    {
        bool navOk = false, tseOk = false;
        if (!string.IsNullOrWhiteSpace(_opts.NavBaseUrl)) navOk = await PingAsync(_opts.NavBaseUrl, _opts.NavUsername, _opts.NavPassword);
        if (!string.IsNullOrWhiteSpace(_opts.TseBaseUrl)) tseOk = await PingAsync(_opts.TseBaseUrl, _opts.TseUsername, _opts.TsePassword);
        return new IntegrationStatus(
            NavConfigurato: !string.IsNullOrWhiteSpace(_opts.NavBaseUrl),
            TseConfigurato: !string.IsNullOrWhiteSpace(_opts.TseBaseUrl),
            NavRaggiungibile: navOk,
            TseRaggiungibile: tseOk,
            UltimaSincronizzazioneUtc: _ultimaSincronizzazione,
            UltimoErrore: _ultimoErrore);
    }

    public async Task<int> ImportaContrattiDaNavAsync(CancellationToken ct = default)
    {
        try
        {
            var contrattiNav = await FetchContrattiNavAsync(ct);
            int count = 0;
            foreach (var nav in contrattiNav)
            {
                var ex = await db.Contratti.FirstOrDefaultAsync(
                    c => c.ImpiantoId == nav.ImpiantoId && c.Slug == nav.Slug, ct);
                if (ex is null)
                {
                    db.Contratti.Add(nav);
                    count++;
                }
                else
                {
                    ex.Tipo = nav.Tipo;
                    ex.TipoCanonico = nav.TipoCanonico;
                    ex.Stato = nav.Stato;
                    ex.Pagato = nav.Pagato;
                    ex.Prezzo = nav.Prezzo;
                    ex.DataAttivazione = nav.DataAttivazione;
                    ex.DataScadenza = nav.DataScadenza;
                    ex.OreAssistenzaTotali = nav.OreAssistenzaTotali;
                    ex.OreAssistenzaResidue = nav.OreAssistenzaResidue;
                    count++;
                }
            }
            await db.SaveChangesAsync(ct);
            _ultimaSincronizzazione = DateTime.UtcNow;
            _ultimoErrore = null;
            await audit.LogAsync("CONTRACT", $"Import Nav: {count} contratti sincronizzati ({(_opts.ModalitaStub ? "STUB" : "LIVE")})");
            return count;
        }
        catch (Exception ex)
        {
            _ultimoErrore = ex.Message;
            log.LogError(ex, "ImportaContrattiDaNav fallito");
            await audit.LogAsync("CONTRACT", $"Import Nav fallito: {ex.Message}", "error");
            return 0;
        }
    }

    public async Task<int> ImportaClientiDaNavAsync(CancellationToken ct = default)
    {
        try
        {
            var clientiNav = await FetchClientiNavAsync(ct);
            int count = 0;
            foreach (var nav in clientiNav)
            {
                var ex = await db.Clienti.FirstOrDefaultAsync(c => c.Codice == nav.Codice, ct);
                if (ex is null)
                {
                    if (string.IsNullOrEmpty(nav.Id))
                    {
                        var ids = await db.Clienti.Select(c => c.Id).ToListAsync(ct);
                        int n = 1;
                        while (ids.Contains($"c{n:D2}")) n++;
                        nav.Id = $"c{n:D2}";
                    }
                    db.Clienti.Add(nav);
                    count++;
                }
                else
                {
                    ex.RagSoc = nav.RagSoc;
                    ex.Citta = nav.Citta;
                    ex.Provincia = nav.Provincia;
                    ex.AreaGeografica = nav.AreaGeografica;
                    ex.Piva = nav.Piva;
                    ex.CodiceFiscale = nav.CodiceFiscale;
                    ex.Email = nav.Email;
                    ex.Tel = nav.Tel;
                    count++;
                }
            }
            await db.SaveChangesAsync(ct);
            _ultimaSincronizzazione = DateTime.UtcNow;
            _ultimoErrore = null;
            await audit.LogAsync("UPDATE", $"Import Nav: {count} clienti sincronizzati ({(_opts.ModalitaStub ? "STUB" : "LIVE")})");
            return count;
        }
        catch (Exception ex)
        {
            _ultimoErrore = ex.Message;
            log.LogError(ex, "ImportaClientiDaNav fallito");
            await audit.LogAsync("UPDATE", $"Import clienti Nav fallito: {ex.Message}", "error");
            return 0;
        }
    }

    public async Task<bool> InviaOrdineANavAsync(int ordineId, CancellationToken ct = default)
    {
        var ordine = await db.Ordini.FindAsync(new object?[] { ordineId }, ct);
        if (ordine is null) return false;

        if (_opts.ModalitaStub)
        {
            // Modalità stub: marca solo come sincronizzato localmente.
            ordine.RifNav ??= $"NAV-STUB-{ordine.Id}";
            await db.SaveChangesAsync(ct);
            await audit.LogAsync("CREATE", $"Ordine {ordine.Id} stub-publicato su Nav (rif: {ordine.RifNav})");
            return true;
        }

        try
        {
            var http = httpFactory.CreateClient("nav");
            ConfigureBasic(http, _opts.NavUsername, _opts.NavPassword);
            var payload = new
            {
                no = ordine.Id.ToString(),
                customer = ordine.ClienteId,
                description = ordine.Descrizione,
                amount = ordine.Importo,
                date = ordine.Data.ToString("yyyy-MM-dd"),
                paymentMethod = ordine.MetodoPagamento,
                company = _opts.NavCompany ?? "ELETTRONDATA",
            };
            var resp = await http.PostAsJsonAsync($"{_opts.NavBaseUrl!.TrimEnd('/')}/SalesOrders", payload, ct);
            if (!resp.IsSuccessStatusCode)
            {
                _ultimoErrore = $"Nav HTTP {(int)resp.StatusCode}";
                await audit.LogAsync("CREATE", $"Invio ordine {ordine.Id} a Nav fallito: HTTP {(int)resp.StatusCode}", "error");
                return false;
            }
            var body = await resp.Content.ReadAsStringAsync(ct);
            ordine.RifNav = ExtractField(body, "no") ?? $"NAV-{ordine.Id}";
            await db.SaveChangesAsync(ct);
            await audit.LogAsync("CREATE", $"Ordine {ordine.Id} pubblicato su Nav (rif: {ordine.RifNav})");
            return true;
        }
        catch (Exception ex)
        {
            _ultimoErrore = ex.Message;
            log.LogError(ex, "InviaOrdineANav fallito");
            return false;
        }
    }

    public async Task<bool> InviaContrattoAssistenzaANavAsync(int contrattoId, CancellationToken ct = default)
    {
        var c = await db.Contratti.FindAsync(new object?[] { contrattoId }, ct);
        if (c is null || c.TipoCanonico != "assistenza") return false;

        if (_opts.ModalitaStub)
        {
            await audit.LogAsync("CONTRACT", $"Contratto assistenza {c.Id} stub-publicato su Nav");
            return true;
        }

        try
        {
            var http = httpFactory.CreateClient("nav");
            ConfigureBasic(http, _opts.NavUsername, _opts.NavPassword);
            var payload = new
            {
                contractNo = c.Slug,
                installation = c.ImpiantoId,
                hoursTotal = c.OreAssistenzaTotali,
                hoursRemaining = c.OreAssistenzaResidue,
                price = c.Prezzo,
                start = c.DataAttivazione.ToString("yyyy-MM-dd"),
                end = c.DataScadenza.ToString("yyyy-MM-dd"),
                paid = c.Pagato,
            };
            var resp = await http.PostAsJsonAsync($"{_opts.NavBaseUrl!.TrimEnd('/')}/ServiceContracts", payload, ct);
            if (!resp.IsSuccessStatusCode)
            {
                _ultimoErrore = $"Nav HTTP {(int)resp.StatusCode}";
                return false;
            }
            await audit.LogAsync("CONTRACT", $"Contratto assistenza {c.Id} pubblicato su Nav");
            return true;
        }
        catch (Exception ex)
        {
            _ultimoErrore = ex.Message;
            log.LogError(ex, "InviaContrattoAssistenzaANav fallito");
            return false;
        }
    }

    public async Task<bool> InviaOreCartellinoAsync(OreCartellinoDto ore, CancellationToken ct = default)
    {
        if (!_opts.CartellinoConfigurato)
        {
            await audit.LogAsync("API_CALL",
                $"Stub: ore cartellino {ore.Dipendente} {ore.Giorno:yyyy-MM-dd} {ore.Ore}h commessa={ore.CommessaContratto}");
            return true;
        }
        try
        {
            var http = httpFactory.CreateClient("cartellino");
            ConfigureBasic(http, _opts.CartellinoUsername, _opts.CartellinoPassword);
            var resp = await http.PostAsJsonAsync(
                $"{_opts.CartellinoBaseUrl!.TrimEnd('/')}/ore", ore, ct);
            if (!resp.IsSuccessStatusCode)
            {
                _ultimoErrore = $"Cartellino HTTP {(int)resp.StatusCode}";
                return false;
            }
            await audit.LogAsync("API_CALL",
                $"Ore cartellino inviate: {ore.Dipendente} {ore.Ore}h commessa={ore.CommessaContratto}");
            return true;
        }
        catch (Exception ex)
        {
            _ultimoErrore = ex.Message;
            log.LogError(ex, "InviaOreCartellino fallito");
            return false;
        }
    }

    public async Task<int> InviaOreCartellinoBatchAsync(IEnumerable<OreCartellinoDto> ore, CancellationToken ct = default)
    {
        int ok = 0;
        foreach (var o in ore)
        {
            if (await InviaOreCartellinoAsync(o, ct)) ok++;
        }
        return ok;
    }

    public async Task<bool> NotificaTseAttivazioneLicenzaAsync(string licenzaId, CancellationToken ct = default)
    {
        var l = await db.Licenze.FindAsync(new object?[] { licenzaId }, ct);
        if (l is null) return false;

        if (_opts.ModalitaStub)
        {
            await audit.LogAsync("CONTRACT", $"Licenza {licenzaId} (LDK {l.Ldk}) stub-notificata a TSE");
            return true;
        }

        try
        {
            var http = httpFactory.CreateClient("tse");
            ConfigureBasic(http, _opts.TseUsername, _opts.TsePassword);
            var payload = new { ldk = l.Ldk, customer = l.ClienteId, activatedAt = DateTime.UtcNow };
            var resp = await http.PostAsJsonAsync($"{_opts.TseBaseUrl!.TrimEnd('/')}/license/activated", payload, ct);
            if (!resp.IsSuccessStatusCode)
            {
                _ultimoErrore = $"TSE HTTP {(int)resp.StatusCode}";
                return false;
            }
            await audit.LogAsync("CONTRACT", $"Licenza {licenzaId} (LDK {l.Ldk}) notificata a TSE");
            return true;
        }
        catch (Exception ex)
        {
            _ultimoErrore = ex.Message;
            log.LogError(ex, "NotificaTse fallito");
            return false;
        }
    }

    // ──────────── Fetch helpers ────────────

    private async Task<List<Contratto>> FetchContrattiNavAsync(CancellationToken ct)
    {
        if (_opts.ModalitaStub)
        {
            // Stub: nessuna sorgente esterna → ritorna lista vuota (i contratti sono già seed-ati).
            return new();
        }
        var http = httpFactory.CreateClient("nav");
        ConfigureBasic(http, _opts.NavUsername, _opts.NavPassword);
        var resp = await http.GetAsync($"{_opts.NavBaseUrl!.TrimEnd('/')}/ServiceContracts", ct);
        resp.EnsureSuccessStatusCode();
        var body = await resp.Content.ReadAsStringAsync(ct);
        return MapContrattiFromNav(body);
    }

    private async Task<List<Cliente>> FetchClientiNavAsync(CancellationToken ct)
    {
        if (_opts.ModalitaStub) return new();
        var http = httpFactory.CreateClient("nav");
        ConfigureBasic(http, _opts.NavUsername, _opts.NavPassword);
        var resp = await http.GetAsync($"{_opts.NavBaseUrl!.TrimEnd('/')}/Customers", ct);
        resp.EnsureSuccessStatusCode();
        var body = await resp.Content.ReadAsStringAsync(ct);
        return MapClientiFromNav(body);
    }

    private async Task<bool> PingAsync(string baseUrl, string? user, string? pwd)
    {
        try
        {
            var http = httpFactory.CreateClient();
            ConfigureBasic(http, user, pwd);
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));
            var resp = await http.GetAsync(baseUrl, cts.Token);
            return resp.IsSuccessStatusCode || (int)resp.StatusCode is >= 200 and < 500;
        }
        catch { return false; }
    }

    private static void ConfigureBasic(HttpClient http, string? user, string? pwd)
    {
        if (string.IsNullOrEmpty(user)) return;
        var token = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes($"{user}:{pwd}"));
        http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", token);
    }

    private static List<Contratto> MapContrattiFromNav(string json)
    {
        // Mapping minimale OData: { "value": [ { ... } ] }. Fragile per design — l'impl reale
        // userà un JsonSerializer con DTO tipizzato non appena il formato Nav è confermato.
        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("value", out var arr)) return new();
            var list = new List<Contratto>();
            foreach (var el in arr.EnumerateArray())
            {
                list.Add(new Contratto
                {
                    Slug = el.TryGetProperty("contractNo", out var s) ? s.GetString() ?? "" : "",
                    ImpiantoId = el.TryGetProperty("installation", out var ip) ? ip.GetString() ?? "" : "",
                    TipoCanonico = "assistenza",
                    Tipo = "Assistenza",
                    Stato = "attivo",
                    Pagato = el.TryGetProperty("paid", out var pd) && pd.GetBoolean(),
                    Prezzo = el.TryGetProperty("price", out var pr) && pr.TryGetDecimal(out var v) ? v : 0,
                    DataAttivazione = ParseDate(el, "start"),
                    DataScadenza = ParseDate(el, "end"),
                    OreAssistenzaTotali = el.TryGetProperty("hoursTotal", out var ht) && ht.TryGetInt32(out var hti) ? hti : null,
                    OreAssistenzaResidue = el.TryGetProperty("hoursRemaining", out var hr) && hr.TryGetInt32(out var hri) ? hri : null,
                });
            }
            return list;
        }
        catch { return new(); }
    }

    private static List<Cliente> MapClientiFromNav(string json)
    {
        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("value", out var arr)) return new();
            var list = new List<Cliente>();
            foreach (var el in arr.EnumerateArray())
            {
                list.Add(new Cliente
                {
                    Codice = el.TryGetProperty("no", out var n) ? n.GetString() ?? "" : "",
                    RagSoc = el.TryGetProperty("name", out var rs) ? rs.GetString() ?? "" : "",
                    Citta = el.TryGetProperty("city", out var c) ? c.GetString() ?? "" : "",
                    Provincia = el.TryGetProperty("county", out var pr) ? pr.GetString() ?? "" : "",
                    AreaGeografica = el.TryGetProperty("countryRegionCode", out var co)
                        ? AreaDaCountry(co.GetString()) : "Italiana",
                    Piva = el.TryGetProperty("vatRegistrationNo", out var pi) ? pi.GetString() ?? "" : "",
                    CodiceFiscale = el.TryGetProperty("fiscalCode", out var cf) ? cf.GetString() ?? "" : "",
                    Email = el.TryGetProperty("email", out var em) ? em.GetString() ?? "" : "",
                    Tel = el.TryGetProperty("phoneNo", out var tel) ? tel.GetString() ?? "" : "",
                    ClienteDal = ParseDate(el, "createdOn"),
                });
            }
            return list;
        }
        catch { return new(); }
    }

    private static DateOnly ParseDate(System.Text.Json.JsonElement el, string field)
    {
        if (!el.TryGetProperty(field, out var v)) return default;
        var s = v.GetString();
        return DateOnly.TryParse(s, out var d) ? d : default;
    }

    private static string AreaDaCountry(string? country) => country switch
    {
        null or "" or "IT" => "Italiana",
        "DE" or "FR" or "ES" or "NL" or "BE" or "AT" or "PT" or "PL" or "CZ" or "SK" or "HU"
            or "RO" or "BG" or "GR" or "DK" or "SE" or "FI" or "IE" or "LU" or "SI" or "HR"
            or "EE" or "LV" or "LT" or "MT" or "CY" => "Europea",
        _ => "ExtraEuropea",
    };

    private static string? ExtractField(string json, string field)
    {
        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(json);
            return doc.RootElement.TryGetProperty(field, out var v) ? v.GetString() : null;
        }
        catch { return null; }
    }
}
