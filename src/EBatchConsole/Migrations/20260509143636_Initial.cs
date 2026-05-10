using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EBatchConsole.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    DisplayName = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Ruolo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ClienteId = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                    Stato = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Bloccato = table.Column<bool>(type: "boolean", nullable: false),
                    MotivoBlocco = table.Column<string>(type: "character varying(280)", maxLength: 280, nullable: true),
                    UltimoAccesso = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DnAd = table.Column<string>(type: "character varying(280)", maxLength: 280, nullable: true),
                    ProviderAuth = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Density = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Palette = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Tema = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Lingua = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    KpisCsv = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "clienti",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    Codice = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    RagSoc = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Citta = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Provincia = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false),
                    AreaGeografica = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Piva = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CodiceFiscale = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Referente = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Email = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Tel = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Settore = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ClienteDal = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clienti", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "cpp_listino",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Cluster = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Livello = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    PrezzoListinoPerPdcAnno = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    ScontoPerc = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    CanoneNettoPerPdcAnno = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    Versione = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ValidoDal = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cpp_listino", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "log_ebatch",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Millis = table.Column<int>(type: "integer", nullable: false),
                    Livello = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Codice = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ImpiantoId = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    Tag = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Valore = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Messaggio = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_log_ebatch", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "log_sito",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Livello = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Azione = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Utente = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Dettaglio = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Ip = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_log_sito", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "permessi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Area = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Admin = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false),
                    Tecnico = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false),
                    Amministrazione = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false),
                    Commerciale = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false),
                    Viewer = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false),
                    Cliente = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_permessi", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "solleciti",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ImpiantoId = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    ContrattoSlug = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    Data = table.Column<DateOnly>(type: "date", nullable: false),
                    Oggetto = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Mittente = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Stato = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_solleciti", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "variabili_sistema",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    HeartbeatTimeoutMinuti = table.Column<int>(type: "integer", nullable: false),
                    RetentionLogSitoGiorni = table.Column<int>(type: "integer", nullable: false),
                    RetentionLogEbatchGiorni = table.Column<int>(type: "integer", nullable: false),
                    BackupSpecialeFrequenzaGiorni = table.Column<int>(type: "integer", nullable: false),
                    SogliaScadenzaLicenza = table.Column<int>(type: "integer", nullable: false),
                    MittenteSolleciti = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    CcSolleciti = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    PreavvisoDisdettaCppGiorni = table.Column<int>(type: "integer", nullable: false),
                    ModificatoIl = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModificatoDa = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_variabili_sistema", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserPasskeys",
                columns: table => new
                {
                    CredentialId = table.Column<byte[]>(type: "bytea", maxLength: 1024, nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    Data = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserPasskeys", x => x.CredentialId);
                    table.ForeignKey(
                        name: "FK_AspNetUserPasskeys_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    RoleId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    LoginProvider = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "impianti",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    ClienteId = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    Nome = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Ldk = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    PlcTipo = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    PlcVer = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    PlcHwVersion = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    EbatchVer = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Online = table.Column<bool>(type: "boolean", nullable: false),
                    HeartbeatSec = table.Column<int>(type: "integer", nullable: true),
                    OnlineDa = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    OfflineDa = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IpAddress = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Installato = table.Column<DateOnly>(type: "date", nullable: false),
                    UltimoBackup = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    BackupOk = table.Column<bool>(type: "boolean", nullable: false),
                    UltimoBackupLocaleConfermato = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    OreAssistenzaTot = table.Column<int>(type: "integer", nullable: false),
                    ReqBackupLocale = table.Column<bool>(type: "boolean", nullable: false),
                    ReqBackupSpeciale = table.Column<bool>(type: "boolean", nullable: false),
                    ReqDiscoServizio = table.Column<bool>(type: "boolean", nullable: false),
                    ReqLogCliente = table.Column<bool>(type: "boolean", nullable: false),
                    ReqAnomalie = table.Column<bool>(type: "boolean", nullable: false),
                    Bloccato = table.Column<bool>(type: "boolean", nullable: false),
                    MotivoBlocco = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    RicettaJson = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_impianti", x => x.Id);
                    table.ForeignKey(
                        name: "FK_impianti_clienti_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "clienti",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "licenze",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    Ldk = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    ClienteId = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    Tipo = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Copertura = table.Column<string>(type: "character varying(220)", maxLength: 220, nullable: false),
                    ImpiantiCsv = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ModuliCsv = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Seats = table.Column<int>(type: "integer", nullable: false),
                    Prezzo = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    StatoPagamento = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    DataAttivazione = table.Column<DateOnly>(type: "date", nullable: false),
                    DataScadenza = table.Column<DateOnly>(type: "date", nullable: false),
                    Stato = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Sollecitato = table.Column<int>(type: "integer", nullable: false),
                    RicettaJson = table.Column<string>(type: "jsonb", nullable: true),
                    InizioCollaudoUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FineCollaudoUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CollaudoCompletato = table.Column<bool>(type: "boolean", nullable: false),
                    ImpiantoSnapshotId = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                    ClienteSnapshotId = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_licenze", x => x.Id);
                    table.ForeignKey(
                        name: "FK_licenze_clienti_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "clienti",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ordini",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NumeroCommessa = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    ClienteId = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    Descrizione = table.Column<string>(type: "character varying(280)", maxLength: 280, nullable: false),
                    Data = table.Column<DateOnly>(type: "date", nullable: false),
                    Importo = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    MetodoPagamento = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Note = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Stato = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    RifNav = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    RifTse = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ordini", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ordini_clienti_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "clienti",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "progetti",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ClienteId = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    Descrizione = table.Column<string>(type: "character varying(280)", maxLength: 280, nullable: false),
                    Settore = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    DataInizio = table.Column<DateOnly>(type: "date", nullable: false),
                    DataFine = table.Column<DateOnly>(type: "date", nullable: true),
                    Stato = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_progetti", x => x.Id);
                    table.ForeignKey(
                        name: "FK_progetti_clienti_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "clienti",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "anomalie",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ImpiantoId = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    Ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Livello = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Origine = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Codice = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Descrizione = table.Column<string>(type: "character varying(280)", maxLength: 280, nullable: false),
                    Risolta = table.Column<bool>(type: "boolean", nullable: false),
                    RisoltaIl = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RisoltaDa = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_anomalie", x => x.Id);
                    table.ForeignKey(
                        name: "FK_anomalie_impianti_ImpiantoId",
                        column: x => x.ImpiantoId,
                        principalTable: "impianti",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "assistenze",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ImpiantoId = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    Data = table.Column<DateOnly>(type: "date", nullable: false),
                    Tecnico = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Titolo = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Ore = table.Column<int>(type: "integer", nullable: false),
                    Tipo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_assistenze", x => x.Id);
                    table.ForeignKey(
                        name: "FK_assistenze_impianti_ImpiantoId",
                        column: x => x.ImpiantoId,
                        principalTable: "impianti",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "backup",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ImpiantoId = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    Data = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Esito = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Dimensione = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Durata = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_backup", x => x.Id);
                    table.ForeignKey(
                        name: "FK_backup_impianti_ImpiantoId",
                        column: x => x.ImpiantoId,
                        principalTable: "impianti",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "careplan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ImpiantoId = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    NumeroContratto = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    DataStipula = table.Column<DateOnly>(type: "date", nullable: true),
                    Cluster = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    NumPuntiCarico = table.Column<int>(type: "integer", nullable: false),
                    SistemaPrecedente = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                    Livello = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Opzione = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    SlaOre = table.Column<int>(type: "integer", nullable: false),
                    OrarioCopertura = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    FrequenzaBackup = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    PreavvisoAggiornamentoGiorniLav = table.Column<int>(type: "integer", nullable: false),
                    CheckUpAnnualeOrePerPdc = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    RiduzioneCanonePercOpzione = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    PrezzoListinoCore = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    ScontoPercCore = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    PrezzoNettoCore = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    ModalitaPagamentoCore = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    CanoneListinoOpzA = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    ScontoPercCpp = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    CanoneAnnuo = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    ModalitaPagamentoCpp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Decorrenza = table.Column<DateOnly>(type: "date", nullable: false),
                    Scadenza = table.Column<DateOnly>(type: "date", nullable: false),
                    RinnovoAutomatico = table.Column<bool>(type: "boolean", nullable: false),
                    GiorniPreavvisoDisdetta = table.Column<int>(type: "integer", nullable: false),
                    GiorniPreavvisoVariazioneCanone = table.Column<int>(type: "integer", nullable: false),
                    ProssimaManutenzioneSemestrale = table.Column<DateOnly>(type: "date", nullable: true),
                    ProssimoCheckUpAnnuale = table.Column<DateOnly>(type: "date", nullable: true),
                    VersioneEbatchAttivata = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    VersioneSwPlcAttivata = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    SistemaOperativo = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                    OsBuild = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    DataUltimoAggiornamentoOs = table.Column<DateOnly>(type: "date", nullable: true),
                    ForoCompetente = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Stato = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    DataAttivazioneEffettiva = table.Column<DateOnly>(type: "date", nullable: true),
                    TecnicoResponsabileAttivazione = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    FormazioneOperatoriPartecipanti = table.Column<string>(type: "character varying(280)", maxLength: 280, nullable: true),
                    OsservazioniPendenze = table.Column<string>(type: "character varying(280)", maxLength: 280, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_careplan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_careplan_impianti_ImpiantoId",
                        column: x => x.ImpiantoId,
                        principalTable: "impianti",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "contratti",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ImpiantoId = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    Slug = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    TipoCanonico = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Tipo = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Stato = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Pagato = table.Column<bool>(type: "boolean", nullable: false),
                    Prezzo = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    DataAttivazione = table.Column<DateOnly>(type: "date", nullable: false),
                    DataScadenza = table.Column<DateOnly>(type: "date", nullable: false),
                    Solleciti = table.Column<int>(type: "integer", nullable: false),
                    OreAssistenzaTotali = table.Column<int>(type: "integer", nullable: true),
                    OreAssistenzaResidue = table.Column<int>(type: "integer", nullable: true),
                    Livello = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Opzione = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    CanoneAnnuo = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    RinnovoAutomatico = table.Column<bool>(type: "boolean", nullable: false),
                    GiorniPreavvisoDisdetta = table.Column<int>(type: "integer", nullable: false),
                    OrdineId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contratti", x => x.Id);
                    table.ForeignKey(
                        name: "FK_contratti_impianti_ImpiantoId",
                        column: x => x.ImpiantoId,
                        principalTable: "impianti",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "files",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ImpiantoId = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    Nome = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Tipo = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Size = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    SizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    Data = table.Column<DateOnly>(type: "date", nullable: false),
                    IsNew = table.Column<bool>(type: "boolean", nullable: false),
                    CaricatoDa = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Contenuto = table.Column<byte[]>(type: "bytea", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_files", x => x.Id);
                    table.ForeignKey(
                        name: "FK_files_impianti_ImpiantoId",
                        column: x => x.ImpiantoId,
                        principalTable: "impianti",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tickets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Numero = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    ImpiantoId = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                    ClienteId = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                    Titolo = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Descrizione = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Stato = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Priorita = table.Column<int>(type: "integer", nullable: false),
                    AssegnatoA = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    ApertoDa = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PresoInCarico = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Completato = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    OrePreviste = table.Column<int>(type: "integer", nullable: true),
                    OreUsate = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tickets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tickets_clienti_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "clienti",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tickets_impianti_ImpiantoId",
                        column: x => x.ImpiantoId,
                        principalTable: "impianti",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "versioni",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ImpiantoId = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    Kind = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    Versione = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Data = table.Column<DateOnly>(type: "date", nullable: false),
                    Note = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_versioni", x => x.Id);
                    table.ForeignKey(
                        name: "FK_versioni_impianti_ImpiantoId",
                        column: x => x.ImpiantoId,
                        principalTable: "impianti",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "baseline_pesatura",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CarePlanId = table.Column<int>(type: "integer", nullable: false),
                    Materiale = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    VoloMs = table.Column<int>(type: "integer", nullable: false),
                    TolleranzaKg = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: false),
                    SpillamentoKg = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: false),
                    SetpointRallentamento = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: false),
                    Note = table.Column<string>(type: "character varying(280)", maxLength: 280, nullable: false),
                    RilevatoIl = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_baseline_pesatura", x => x.Id);
                    table.ForeignKey(
                        name: "FK_baseline_pesatura_careplan_CarePlanId",
                        column: x => x.CarePlanId,
                        principalTable: "careplan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "cpp_checklist_attivazione",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CarePlanId = table.Column<int>(type: "integer", nullable: false),
                    Ordine = table.Column<int>(type: "integer", nullable: false),
                    Attivita = table.Column<string>(type: "character varying(280)", maxLength: 280, nullable: false),
                    Eseguita = table.Column<bool>(type: "boolean", nullable: false),
                    DataEsecuzione = table.Column<DateOnly>(type: "date", nullable: true),
                    Tecnico = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Note = table.Column<string>(type: "character varying(280)", maxLength: 280, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cpp_checklist_attivazione", x => x.Id);
                    table.ForeignKey(
                        name: "FK_cpp_checklist_attivazione_careplan_CarePlanId",
                        column: x => x.CarePlanId,
                        principalTable: "careplan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "cpp_config_accesso_remoto",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CarePlanId = table.Column<int>(type: "integer", nullable: false),
                    Strumento = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    IdIndirizzo = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    PortaPlcEthernetIp = table.Column<int>(type: "integer", nullable: true),
                    IpPlcLocale = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    IpPcHostLocale = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    IpNasBackup = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    CredenzialiCustodite = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    DataConfigIniziale = table.Column<DateOnly>(type: "date", nullable: true),
                    TecnicoVerifica = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    DataVerifica = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Sospeso = table.Column<bool>(type: "boolean", nullable: false),
                    MotivoSospensione = table.Column<string>(type: "character varying(280)", maxLength: 280, nullable: true),
                    SospensioneDa = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    SospensioneA = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cpp_config_accesso_remoto", x => x.Id);
                    table.ForeignKey(
                        name: "FK_cpp_config_accesso_remoto_careplan_CarePlanId",
                        column: x => x.CarePlanId,
                        principalTable: "careplan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "cpp_config_hardware",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CarePlanId = table.Column<int>(type: "integer", nullable: false),
                    PlcModello = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    PlcFirmware = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    BilanceInerti = table.Column<int>(type: "integer", nullable: false),
                    BilanceCemento = table.Column<int>(type: "integer", nullable: false),
                    BilanceAcqua = table.Column<int>(type: "integer", nullable: false),
                    SondeUmidita = table.Column<bool>(type: "boolean", nullable: false),
                    NumCelleCarico = table.Column<int>(type: "integer", nullable: false),
                    UltimaTaratura = table.Column<DateOnly>(type: "date", nullable: true),
                    PcHostMarcaModello = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    PcCpu = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    PcRam = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    PcHd = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    IpPlcLocale = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    IpPcHostLocale = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    SwitchRouter = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    AccessoRemotoTipo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    NasIp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    NasCapacita = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cpp_config_hardware", x => x.Id);
                    table.ForeignKey(
                        name: "FK_cpp_config_hardware_careplan_CarePlanId",
                        column: x => x.CarePlanId,
                        principalTable: "careplan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "cpp_log_accesso_remoto",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CarePlanId = table.Column<int>(type: "integer", nullable: false),
                    Inizio = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Fine = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Tecnico = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Strumento = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    AttivitaSvolta = table.Column<string>(type: "character varying(280)", maxLength: 280, nullable: false),
                    IpRemoto = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cpp_log_accesso_remoto", x => x.Id);
                    table.ForeignKey(
                        name: "FK_cpp_log_accesso_remoto_careplan_CarePlanId",
                        column: x => x.CarePlanId,
                        principalTable: "careplan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "cpp_protocollo_backup_autonomo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CarePlanId = table.Column<int>(type: "integer", nullable: false),
                    CopieDaConservare = table.Column<int>(type: "integer", nullable: false),
                    FrequenzaMinima = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    OrarioConsigliato = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    SupportoDestinazione = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    PosizioneConservazione = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    EmailComunicazioneEsito = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    ProtocolloAccettato = table.Column<bool>(type: "boolean", nullable: false),
                    DataAccettazione = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cpp_protocollo_backup_autonomo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_cpp_protocollo_backup_autonomo_careplan_CarePlanId",
                        column: x => x.CarePlanId,
                        principalTable: "careplan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "cpp_referente_tecnico",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CarePlanId = table.Column<int>(type: "integer", nullable: false),
                    Nome = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Telefono = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Email = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Ruolo = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cpp_referente_tecnico", x => x.Id);
                    table.ForeignKey(
                        name: "FK_cpp_referente_tecnico_careplan_CarePlanId",
                        column: x => x.CarePlanId,
                        principalTable: "careplan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "cpp_registro_backup_autonomo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CarePlanId = table.Column<int>(type: "integer", nullable: false),
                    DataEsecuzione = table.Column<DateOnly>(type: "date", nullable: false),
                    Eseguito = table.Column<bool>(type: "boolean", nullable: false),
                    DimensioneFile = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    IntegritaVerificata = table.Column<bool>(type: "boolean", nullable: false),
                    AnomalieRiscontrate = table.Column<string>(type: "character varying(280)", maxLength: 280, nullable: true),
                    ComunicatoAElettrondata = table.Column<bool>(type: "boolean", nullable: false),
                    DataComunicazione = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    NomeFile = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                    Tecnico = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cpp_registro_backup_autonomo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_cpp_registro_backup_autonomo_careplan_CarePlanId",
                        column: x => x.CarePlanId,
                        principalTable: "careplan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "cpp_report_semestrale",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CarePlanId = table.Column<int>(type: "integer", nullable: false),
                    Anno = table.Column<int>(type: "integer", nullable: false),
                    Semestre = table.Column<int>(type: "integer", nullable: false),
                    DataGenerazione = table.Column<DateOnly>(type: "date", nullable: false),
                    ResponsabileReportistica = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    SemaforoStato = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    CommentoStato = table.Column<string>(type: "character varying(280)", maxLength: 280, nullable: true),
                    AttivitaEseguite = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Raccomandazioni = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    PianoProssimoSemestre = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Pdf = table.Column<byte[]>(type: "bytea", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cpp_report_semestrale", x => x.Id);
                    table.ForeignKey(
                        name: "FK_cpp_report_semestrale_careplan_CarePlanId",
                        column: x => x.CarePlanId,
                        principalTable: "careplan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "cpp_responsabilita_opzione",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CarePlanId = table.Column<int>(type: "integer", nullable: false),
                    CodiceAttivita = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    EtichettaAttivita = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ResponsabileOpzA = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    ResponsabileOpzB = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    ResponsabileOpzC = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cpp_responsabilita_opzione", x => x.Id);
                    table.ForeignKey(
                        name: "FK_cpp_responsabilita_opzione_careplan_CarePlanId",
                        column: x => x.CarePlanId,
                        principalTable: "careplan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "cpp_servizi_inclusi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CarePlanId = table.Column<int>(type: "integer", nullable: false),
                    Codice = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Etichetta = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    DescrizionePerLivello = table.Column<string>(type: "character varying(280)", maxLength: 280, nullable: false),
                    Incluso = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cpp_servizi_inclusi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_cpp_servizi_inclusi_careplan_CarePlanId",
                        column: x => x.CarePlanId,
                        principalTable: "careplan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "kpi_semestrali",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CarePlanId = table.Column<int>(type: "integer", nullable: false),
                    Anno = table.Column<int>(type: "integer", nullable: false),
                    Semestre = table.Column<int>(type: "integer", nullable: false),
                    Categoria = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Codice = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Nome = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Descrizione = table.Column<string>(type: "character varying(280)", maxLength: 280, nullable: false),
                    FonteDati = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    OpzioneApplicabile = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    Valore = table.Column<decimal>(type: "numeric(14,4)", precision: 14, scale: 4, nullable: true),
                    Baseline = table.Column<decimal>(type: "numeric(14,4)", precision: 14, scale: 4, nullable: true),
                    SogliaAlertNumerica = table.Column<decimal>(type: "numeric(14,4)", precision: 14, scale: 4, nullable: true),
                    AlertSe = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: true),
                    Esito = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_kpi_semestrali", x => x.Id);
                    table.ForeignKey(
                        name: "FK_kpi_semestrali_careplan_CarePlanId",
                        column: x => x.CarePlanId,
                        principalTable: "careplan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "storico_interventi_cpp",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CarePlanId = table.Column<int>(type: "integer", nullable: false),
                    Data = table.Column<DateOnly>(type: "date", nullable: false),
                    TipoIntervento = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Tecnico = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Descrizione = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Esito = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    OreImpiegate = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_storico_interventi_cpp", x => x.Id);
                    table.ForeignKey(
                        name: "FK_storico_interventi_cpp_careplan_CarePlanId",
                        column: x => x.CarePlanId,
                        principalTable: "careplan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_anomalie_ImpiantoId",
                table: "anomalie",
                column: "ImpiantoId");

            migrationBuilder.CreateIndex(
                name: "IX_anomalie_Ts",
                table: "anomalie",
                column: "Ts");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserPasskeys_UserId",
                table: "AspNetUserPasskeys",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_assistenze_ImpiantoId",
                table: "assistenze",
                column: "ImpiantoId");

            migrationBuilder.CreateIndex(
                name: "IX_backup_ImpiantoId",
                table: "backup",
                column: "ImpiantoId");

            migrationBuilder.CreateIndex(
                name: "IX_baseline_pesatura_CarePlanId",
                table: "baseline_pesatura",
                column: "CarePlanId");

            migrationBuilder.CreateIndex(
                name: "IX_careplan_ImpiantoId",
                table: "careplan",
                column: "ImpiantoId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_careplan_NumeroContratto",
                table: "careplan",
                column: "NumeroContratto",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_contratti_ImpiantoId_Slug",
                table: "contratti",
                columns: new[] { "ImpiantoId", "Slug" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cpp_checklist_attivazione_CarePlanId_Ordine",
                table: "cpp_checklist_attivazione",
                columns: new[] { "CarePlanId", "Ordine" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cpp_config_accesso_remoto_CarePlanId",
                table: "cpp_config_accesso_remoto",
                column: "CarePlanId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cpp_config_hardware_CarePlanId",
                table: "cpp_config_hardware",
                column: "CarePlanId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cpp_listino_Cluster_Livello_Versione",
                table: "cpp_listino",
                columns: new[] { "Cluster", "Livello", "Versione" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cpp_log_accesso_remoto_CarePlanId",
                table: "cpp_log_accesso_remoto",
                column: "CarePlanId");

            migrationBuilder.CreateIndex(
                name: "IX_cpp_log_accesso_remoto_Inizio",
                table: "cpp_log_accesso_remoto",
                column: "Inizio");

            migrationBuilder.CreateIndex(
                name: "IX_cpp_protocollo_backup_autonomo_CarePlanId",
                table: "cpp_protocollo_backup_autonomo",
                column: "CarePlanId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cpp_referente_tecnico_CarePlanId",
                table: "cpp_referente_tecnico",
                column: "CarePlanId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cpp_registro_backup_autonomo_CarePlanId_DataEsecuzione",
                table: "cpp_registro_backup_autonomo",
                columns: new[] { "CarePlanId", "DataEsecuzione" });

            migrationBuilder.CreateIndex(
                name: "IX_cpp_report_semestrale_CarePlanId_Anno_Semestre",
                table: "cpp_report_semestrale",
                columns: new[] { "CarePlanId", "Anno", "Semestre" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cpp_responsabilita_opzione_CarePlanId_CodiceAttivita",
                table: "cpp_responsabilita_opzione",
                columns: new[] { "CarePlanId", "CodiceAttivita" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cpp_servizi_inclusi_CarePlanId_Codice",
                table: "cpp_servizi_inclusi",
                columns: new[] { "CarePlanId", "Codice" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_files_ImpiantoId",
                table: "files",
                column: "ImpiantoId");

            migrationBuilder.CreateIndex(
                name: "IX_impianti_ClienteId",
                table: "impianti",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_kpi_semestrali_CarePlanId_Anno_Semestre_Codice_OpzioneAppli~",
                table: "kpi_semestrali",
                columns: new[] { "CarePlanId", "Anno", "Semestre", "Codice", "OpzioneApplicabile" });

            migrationBuilder.CreateIndex(
                name: "IX_licenze_ClienteId",
                table: "licenze",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_licenze_Ldk",
                table: "licenze",
                column: "Ldk",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_log_ebatch_Ts",
                table: "log_ebatch",
                column: "Ts");

            migrationBuilder.CreateIndex(
                name: "IX_log_sito_Ts",
                table: "log_sito",
                column: "Ts");

            migrationBuilder.CreateIndex(
                name: "IX_ordini_ClienteId",
                table: "ordini",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_ordini_NumeroCommessa",
                table: "ordini",
                column: "NumeroCommessa",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_progetti_ClienteId",
                table: "progetti",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_storico_interventi_cpp_CarePlanId",
                table: "storico_interventi_cpp",
                column: "CarePlanId");

            migrationBuilder.CreateIndex(
                name: "IX_tickets_ClienteId",
                table: "tickets",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_tickets_ImpiantoId",
                table: "tickets",
                column: "ImpiantoId");

            migrationBuilder.CreateIndex(
                name: "IX_tickets_Numero",
                table: "tickets",
                column: "Numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_versioni_ImpiantoId",
                table: "versioni",
                column: "ImpiantoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "anomalie");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserPasskeys");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "assistenze");

            migrationBuilder.DropTable(
                name: "backup");

            migrationBuilder.DropTable(
                name: "baseline_pesatura");

            migrationBuilder.DropTable(
                name: "contratti");

            migrationBuilder.DropTable(
                name: "cpp_checklist_attivazione");

            migrationBuilder.DropTable(
                name: "cpp_config_accesso_remoto");

            migrationBuilder.DropTable(
                name: "cpp_config_hardware");

            migrationBuilder.DropTable(
                name: "cpp_listino");

            migrationBuilder.DropTable(
                name: "cpp_log_accesso_remoto");

            migrationBuilder.DropTable(
                name: "cpp_protocollo_backup_autonomo");

            migrationBuilder.DropTable(
                name: "cpp_referente_tecnico");

            migrationBuilder.DropTable(
                name: "cpp_registro_backup_autonomo");

            migrationBuilder.DropTable(
                name: "cpp_report_semestrale");

            migrationBuilder.DropTable(
                name: "cpp_responsabilita_opzione");

            migrationBuilder.DropTable(
                name: "cpp_servizi_inclusi");

            migrationBuilder.DropTable(
                name: "files");

            migrationBuilder.DropTable(
                name: "kpi_semestrali");

            migrationBuilder.DropTable(
                name: "licenze");

            migrationBuilder.DropTable(
                name: "log_ebatch");

            migrationBuilder.DropTable(
                name: "log_sito");

            migrationBuilder.DropTable(
                name: "ordini");

            migrationBuilder.DropTable(
                name: "permessi");

            migrationBuilder.DropTable(
                name: "progetti");

            migrationBuilder.DropTable(
                name: "solleciti");

            migrationBuilder.DropTable(
                name: "storico_interventi_cpp");

            migrationBuilder.DropTable(
                name: "tickets");

            migrationBuilder.DropTable(
                name: "variabili_sistema");

            migrationBuilder.DropTable(
                name: "versioni");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "careplan");

            migrationBuilder.DropTable(
                name: "impianti");

            migrationBuilder.DropTable(
                name: "clienti");
        }
    }
}
