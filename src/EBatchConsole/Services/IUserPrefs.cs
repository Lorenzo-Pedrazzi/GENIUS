using EBatchConsole.Data;
using EBatchConsole.Domain;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;

namespace EBatchConsole.Services;

public record UserPrefsModel(string Density, string Palette, string[] Kpis, string Tema, string Lingua);

public interface IUserPrefs
{
    Task<UserPrefsModel> GetAsync();
    Task SetDensityAsync(string density);
    Task SetPaletteAsync(string palette);
    Task SetKpisAsync(IEnumerable<string> kpis);
    Task SetTemaAsync(string tema);
    Task SetLinguaAsync(string lingua);
}

public class UserPrefs(
    AuthenticationStateProvider authState,
    UserManager<ApplicationUser> users) : IUserPrefs
{
    private async Task<ApplicationUser?> CurrentAsync()
    {
        var s = await authState.GetAuthenticationStateAsync();
        if (s.User?.Identity?.IsAuthenticated != true) return null;
        return await users.GetUserAsync(s.User);
    }

    public async Task<UserPrefsModel> GetAsync()
    {
        var u = await CurrentAsync();
        if (u is null) return new("comfortable", "ink", KpiCatalog.Defaults.ToArray(), "auto", "it");
        var kpis = string.IsNullOrEmpty(u.KpisCsv)
            ? KpiCatalog.Defaults.ToArray()
            : u.KpisCsv.Split(',', StringSplitOptions.RemoveEmptyEntries);
        return new(u.Density, u.Palette, kpis, u.Tema, u.Lingua);
    }

    public async Task SetDensityAsync(string density)
    {
        var u = await CurrentAsync(); if (u is null) return;
        u.Density = density; await users.UpdateAsync(u);
    }

    public async Task SetPaletteAsync(string palette)
    {
        var u = await CurrentAsync(); if (u is null) return;
        u.Palette = palette; await users.UpdateAsync(u);
    }

    public async Task SetKpisAsync(IEnumerable<string> kpis)
    {
        var u = await CurrentAsync(); if (u is null) return;
        u.KpisCsv = string.Join(",", kpis); await users.UpdateAsync(u);
    }

    public async Task SetTemaAsync(string tema)
    {
        var u = await CurrentAsync(); if (u is null) return;
        u.Tema = tema; await users.UpdateAsync(u);
    }

    public async Task SetLinguaAsync(string lingua)
    {
        var u = await CurrentAsync(); if (u is null) return;
        u.Lingua = lingua; await users.UpdateAsync(u);
    }
}
