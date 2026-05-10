using System.Text;
using System.Threading.RateLimiting;
using EBatchConsole.Components;
using EBatchConsole.Components.Account;
using EBatchConsole.Data;
using EBatchConsole.Domain;
using EBatchConsole.Endpoints;
using EBatchConsole.Jobs;
using EBatchConsole.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace EBatchConsole;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // ─── Razor + Blazor Server + API controller ───
        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents();
        builder.Services.AddControllers();

        builder.Services.AddCascadingAuthenticationState();
        builder.Services.AddScoped<IdentityRedirectManager>();
        builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

        // ─── Auth: cookies (Blazor) + JWT (API impianti) ───
        // In Production il segreto DEVE arrivare da user-secrets o vault — niente default.
        var jwtSecret = builder.Configuration["Jwt:Secret"];
        if (string.IsNullOrEmpty(jwtSecret))
        {
            if (builder.Environment.IsProduction())
                throw new InvalidOperationException(
                    "Jwt:Secret non configurato. In Production il segreto JWT deve essere fornito tramite user-secrets, " +
                    "vault o variabile d'ambiente (Jwt__Secret). Lunghezza minima 32 caratteri.");
            jwtSecret = "dev-only-secret-change-me-please-32+chars-required-x";
        }
        if (jwtSecret.Length < 32)
            throw new InvalidOperationException("Jwt:Secret deve essere di almeno 32 caratteri.");

        builder.Services.AddAuthentication(options =>
            {
                options.DefaultScheme = IdentityConstants.ApplicationScheme;
                options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
            })
            .AddIdentityCookies();
        builder.Services.AddAuthentication()
            .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, opt =>
            {
                opt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "ebatch-console",
                    ValidAudience = builder.Configuration["Jwt:Audience"] ?? "ebatch-impianto",
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                };
            });

        builder.Services.AddAuthorization(options =>
        {
            options.AddPolicy("Admin",         p => p.RequireRole(Ruoli.Admin));
            options.AddPolicy("StaffInterno",  p => p.RequireRole(Ruoli.Interni));
            options.AddPolicy("Cliente",       p => p.RequireRole(Ruoli.Cliente));
            options.AddPolicy("LeggeBilancio", p => p.RequireRole(Ruoli.LettoriBilancio));
            options.AddPolicy("Planner",       p => p.RequireRole(Ruoli.OperatoriTicket));
            options.AddPolicy("ApreTicket",    p => p.RequireRole(Ruoli.ApreTicket));
            options.AddPolicy("AssegnaTicket", p => p.RequireRole(Ruoli.AssegnaTicket));
            options.AddPolicy("LavoraTicket",  p => p.RequireRole(Ruoli.LavoraTicket));
            options.AddPolicy("GestoriOrdini", p => p.RequireRole(Ruoli.GestoriOrdini));
            options.AddPolicy("BloccaCliente", p => p.RequireRole(Ruoli.BloccaCliente));
        });

        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        // In Blazor Server più componenti del circuit possono lanciare query in parallelo;
        // con DbContext Scoped si scatena "A second operation was started on this context".
        // Soluzione minima: registrare il DbContext come Transient — ogni service che lo
        // riceve via DI ottiene la propria istanza, niente concorrenza. Identity continua a
        // funzionare perché UserStore richiede il context per ogni operazione.
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString), ServiceLifetime.Transient,
            optionsLifetime: ServiceLifetime.Singleton);
        builder.Services.AddDatabaseDeveloperPageExceptionFilter();

        builder.Services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 6;
                options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
            })
            .AddRoles<IdentityRole>()
            .AddSignInManager()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        // ─── Email + integrations ───
        builder.Services.Configure<SmtpOptions>(builder.Configuration.GetSection("Smtp"));
        builder.Services.AddSingleton<SmtpEmailSender>();
        builder.Services.AddSingleton<IEmailSender<ApplicationUser>>(sp => sp.GetRequiredService<SmtpEmailSender>());
        builder.Services.AddSingleton<IAppEmailSender>(sp => sp.GetRequiredService<SmtpEmailSender>());

        builder.Services.AddHttpContextAccessor();

        // ─── Servizi di dominio (Transient: ogni iniezione crea un'istanza nuova
        //     con il proprio DbContext → niente conflitti di concorrenza con
        //     TabHost che renderizza più pagine attive contemporaneamente). ───
        builder.Services.AddTransient<IAuditService, AuditService>();
        builder.Services.AddTransient<IClientiService, ClientiService>();
        builder.Services.AddTransient<IImpiantiService, ImpiantiService>();
        builder.Services.AddTransient<ILicenzeService, LicenzeService>();
        builder.Services.AddTransient<IContrattiService, ContrattiService>();
        builder.Services.AddTransient<IStoricoService, StoricoService>();
        builder.Services.AddTransient<IFilesService, FilesService>();
        builder.Services.AddTransient<ILogService, LogService>();
        builder.Services.AddTransient<IUtentiService, UtentiService>();
        builder.Services.AddScoped<IUserPrefs, UserPrefs>();
        builder.Services.AddScoped<UiBus>();
        builder.Services.AddTransient<IOrdiniService, OrdiniService>();
        builder.Services.AddTransient<IProgettiService, ProgettiService>();
        builder.Services.AddTransient<IAnomalieService, AnomalieService>();
        builder.Services.AddTransient<ITicketService, TicketService>();
        builder.Services.AddTransient<ICarePlanService, CarePlanService>();
        builder.Services.AddTransient<IVariabiliSistemaService, VariabiliSistemaService>();
        builder.Services.AddTransient<IPagineService, PagineService>();
        builder.Services.AddTransient<ITabService, TabService>();
        builder.Services.AddScoped<IUserIdProvider, UserIdProvider>();
        builder.Services.AddSingleton<RouteResolver>();
        builder.Services.AddSingleton<ILdkService, LdkService>();
        builder.Services.AddSingleton<IPdfService, PdfService>();
        builder.Services.Configure<IntegrationOptions>(builder.Configuration.GetSection("Integrations"));
        builder.Services.AddHttpClient();
        builder.Services.AddHttpClient("nav");
        builder.Services.AddHttpClient("tse");
        builder.Services.AddHttpClient("cartellino");
        builder.Services.AddScoped<IIntegrationStubsService, IntegrationStubsService>();

        // ─── Rate limiting (PDF Api: 429 troppe richieste; PDF Spec tecniche) ───
        var loginPerMin = builder.Configuration.GetValue<int?>("RateLimiting:ApiAuthLoginPerMinute") ?? 10;
        var apiPerMin   = builder.Configuration.GetValue<int?>("RateLimiting:ApiPerMinute")          ?? 120;
        builder.Services.AddRateLimiter(opt =>
        {
            opt.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            opt.AddPolicy("ApiAuthLogin", ctx =>
                RateLimitPartition.GetFixedWindowLimiter(
                    ctx.Connection.RemoteIpAddress?.ToString() ?? "anonymous",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = loginPerMin,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0,
                    }));
            opt.AddPolicy("ApiGeneral", ctx =>
                RateLimitPartition.GetFixedWindowLimiter(
                    ctx.User.FindFirst("ldk")?.Value
                        ?? ctx.Connection.RemoteIpAddress?.ToString()
                        ?? "anonymous",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = apiPerMin,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0,
                    }));
        });

        // ─── Background jobs ───
        builder.Services.AddSingleton<IUiNotifier, UiNotifier>();
        builder.Services.AddScoped<IBackgroundJob, MarcaImpiantiOfflineJob>();
        builder.Services.AddScoped<IBackgroundJob, RicalcolaStatiLicenzeJob>();
        builder.Services.AddScoped<IBackgroundJob, RicalcolaStatiContrattiJob>();
        builder.Services.AddScoped<IBackgroundJob, RicalcolaStatiCarePlanJob>();
        builder.Services.AddScoped<IBackgroundJob, SollecitiAutomaticiJob>();
        builder.Services.AddScoped<IBackgroundJob, GeneraReportSemestraliJob>();
        builder.Services.AddScoped<IBackgroundJob, RetentionLogJob>();
        builder.Services.AddScoped<IBackgroundJob, PromemoriaCheckUpJob>();
        builder.Services.AddSingleton<SchedulerHostedService>();
        builder.Services.AddHostedService(sp => sp.GetRequiredService<SchedulerHostedService>());

        // ─── Auth providers (dual: Local + Ad) ───
        builder.Services.AddScoped<LocalAuthProvider>();
        builder.Services.AddScoped<LdapAuthProvider>();
        builder.Services.AddScoped<IAuthProvider, CompositeAuthProvider>();

        builder.Services.AddSingleton<IJwtService, JwtService>();
        builder.Services.AddSingleton<DateProvider>();

        // ─── HSTS sempre, HTTPS redirect (specifica: SSL obbligatorio) ───
        builder.Services.AddHttpsRedirection(opt =>
        {
            opt.HttpsPort = builder.Configuration.GetValue<int?>("Kestrel:HttpsPort") ?? 5001;
        });
        builder.Services.AddHsts(opt =>
        {
            opt.MaxAge = TimeSpan.FromDays(180);
            opt.IncludeSubDomains = true;
        });

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseMigrationsEndPoint();
        }
        else
        {
            app.UseExceptionHandler("/Error");
            app.UseHsts();
        }

        app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
        // In dev permettiamo anche HTTP (per smoke test API). In prod (Production) HTTPS è obbligatorio.
        if (!app.Environment.IsDevelopment())
            app.UseHttpsRedirection();
        app.UseAntiforgery();
        // Rate limiter applicato solo alle API REST per impianti (PDF Api §429).
        // Escluso da Blazor / SignalR / asset statici per non interferire col circuito interattivo.
        app.UseWhen(
            ctx => ctx.Request.Path.StartsWithSegments("/api"),
            branch => branch.UseRateLimiter());

        // "/" → "/dashboard" (per evitare che la home riceva enhanced nav post-login,
        // che rompeva l'attivazione interactive dei sub-component della Dashboard).
        app.MapGet("/", (HttpContext ctx) =>
        {
            // Se l'utente è cliente, redirige a /cliente; altrimenti dashboard staff.
            if (ctx.User.IsInRole(Domain.Ruoli.Cliente))
                return Results.Redirect("/cliente");
            return Results.Redirect("/dashboard");
        });

        app.MapStaticAssets();
        app.MapControllers();
        app.MapRazorComponents<App>()
            .AddInteractiveServerRenderMode();

        app.MapAdditionalIdentityEndpoints();
        app.MapFileEndpoints();

        // ─── DB migrate + seed ───
        using (var scope = app.Services.CreateScope())
        {
            var sp = scope.ServiceProvider;
            var ctx = sp.GetRequiredService<ApplicationDbContext>();
            ctx.Database.Migrate();
            var seeder = new DataSeeder(
                ctx,
                sp.GetRequiredService<UserManager<ApplicationUser>>(),
                sp.GetRequiredService<RoleManager<IdentityRole>>(),
                sp.GetRequiredService<ILdkService>());
            seeder.SeedAsync().GetAwaiter().GetResult();
        }

        app.Run();
    }
}
