using EBatchConsole.Data;
using EBatchConsole.Domain;
using Microsoft.EntityFrameworkCore;

namespace EBatchConsole.Services;

public interface IVariabiliSistemaService
{
    Task<VariabiliSistema> GetAsync();
    Task UpdateAsync(VariabiliSistema v, string utente);
}

public class VariabiliSistemaService(ApplicationDbContext db, IAuditService audit) : IVariabiliSistemaService
{
    public async Task<VariabiliSistema> GetAsync()
    {
        var v = await db.VariabiliSistema.FirstOrDefaultAsync();
        if (v is null)
        {
            v = new VariabiliSistema();
            db.VariabiliSistema.Add(v);
            await db.SaveChangesAsync();
        }
        return v;
    }

    public async Task UpdateAsync(VariabiliSistema v, string utente)
    {
        var ex = await db.VariabiliSistema.FirstOrDefaultAsync();
        if (ex is null) { db.VariabiliSistema.Add(v); }
        else
        {
            db.Entry(ex).CurrentValues.SetValues(v);
            ex.ModificatoIl = DateTime.UtcNow;
            ex.ModificatoDa = utente;
        }
        await db.SaveChangesAsync();
        await audit.LogAsync("UPDATE", "Variabili di sistema aggiornate", "warn");
    }
}

/// <summary>
/// Genera/valida LDK (chiave licenza). Formato semplice: 4 segmenti hex separati da '-'.
/// In prod la generazione vera userà CryptoSDK Sentinel/HASP — qui formato compatibile.
/// </summary>
public interface ILdkService
{
    string Genera(string clienteId, string impiantoId);
    bool Valida(string ldk);
}

public class LdkService : ILdkService
{
    public string Genera(string clienteId, string impiantoId)
    {
        var seed = Guid.NewGuid().ToString("N");
        return $"EBC-{seed[..4]}-{seed[4..8]}-{seed[8..12]}-{seed[12..16]}".ToUpperInvariant();
    }

    public bool Valida(string ldk)
    {
        if (string.IsNullOrWhiteSpace(ldk)) return false;
        var parts = ldk.Split('-');
        return parts.Length == 5 && parts[0] == "EBC" && parts.Skip(1).All(p => p.Length == 4);
    }
}

// L'implementazione di IIntegrationStubsService è stata spostata nel proprio file
// IIntegrationStubsService.cs (impl reale TSE+Nav con HTTP client e mapping OData).
