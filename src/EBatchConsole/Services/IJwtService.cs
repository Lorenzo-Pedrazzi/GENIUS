using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EBatchConsole.Domain;
using Microsoft.IdentityModel.Tokens;

namespace EBatchConsole.Services;

public interface IJwtService
{
    /// <summary>Token di sessione "impianto" emesso dopo login API con LDK.</summary>
    string EmettiTokenImpianto(string ldk, string impiantoId, string clienteId, string commessa);
    /// <summary>Variante che restituisce anche il jti e la scadenza, per tracciare sessioni attive (PDF Api §409).</summary>
    (string Token, string Jti, DateTime EsipraIl) EmettiTokenImpiantoConJti(string ldk, string impiantoId, string clienteId, string commessa);
    ClaimsPrincipal? ValidaToken(string token);
}

public class JwtService(IConfiguration cfg) : IJwtService
{
    private string Secret => cfg["Jwt:Secret"] ?? "dev-only-secret-change-me-please-32+chars-required";
    private string Issuer => cfg["Jwt:Issuer"] ?? "ebatch-console";
    private string Audience => cfg["Jwt:Audience"] ?? "ebatch-impianto";
    private int LifetimeHours => int.TryParse(cfg["Jwt:LifetimeHours"], out var h) ? h : 24;

    public string EmettiTokenImpianto(string ldk, string impiantoId, string clienteId, string commessa)
        => EmettiTokenImpiantoConJti(ldk, impiantoId, clienteId, commessa).Token;

    public (string Token, string Jti, DateTime EsipraIl) EmettiTokenImpiantoConJti(
        string ldk, string impiantoId, string clienteId, string commessa)
    {
        var jti = Guid.NewGuid().ToString("N");
        var esipraIl = DateTime.UtcNow.AddHours(LifetimeHours);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Jti, jti),
            new("ldk", ldk),
            new("impiantoId", impiantoId),
            new("clienteId", clienteId),
            new("commessa", commessa),
            new(ClaimTypes.NameIdentifier, impiantoId),
            new(ClaimTypes.Role, "Impianto"),
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var jwt = new JwtSecurityToken(
            issuer: Issuer, audience: Audience,
            claims: claims,
            expires: esipraIl,
            signingCredentials: creds);
        var token = new JwtSecurityTokenHandler().WriteToken(jwt);
        return (token, jti, esipraIl);
    }

    public ClaimsPrincipal? ValidaToken(string token)
    {
        try
        {
            var handler = new JwtSecurityTokenHandler();
            var principal = handler.ValidateToken(token, new TokenValidationParameters
            {
                ValidIssuer = Issuer,
                ValidAudience = Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secret)),
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
            }, out _);
            return principal;
        }
        catch { return null; }
    }
}
