using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EBatchConsole.Migrations
{
    /// <inheritdoc />
    public partial class AddJobRuns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GiorniAnticipoPromemoriaCheckup",
                table: "variabili_sistema",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "GiorniAnticipoSollecitoAutomatico",
                table: "variabili_sistema",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MaxSollecitiAutomatici",
                table: "variabili_sistema",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "SchedulerAbilitato",
                table: "variabili_sistema",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "SchedulerIntervalloMinuti",
                table: "variabili_sistema",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "job_runs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    JobNome = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    InizioUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FineUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DurataMs = table.Column<int>(type: "integer", nullable: false),
                    Modifiche = table.Column<int>(type: "integer", nullable: false),
                    Esito = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Riepilogo = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Errore = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_job_runs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_job_runs_JobNome_InizioUtc",
                table: "job_runs",
                columns: new[] { "JobNome", "InizioUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "job_runs");

            migrationBuilder.DropColumn(
                name: "GiorniAnticipoPromemoriaCheckup",
                table: "variabili_sistema");

            migrationBuilder.DropColumn(
                name: "GiorniAnticipoSollecitoAutomatico",
                table: "variabili_sistema");

            migrationBuilder.DropColumn(
                name: "MaxSollecitiAutomatici",
                table: "variabili_sistema");

            migrationBuilder.DropColumn(
                name: "SchedulerAbilitato",
                table: "variabili_sistema");

            migrationBuilder.DropColumn(
                name: "SchedulerIntervalloMinuti",
                table: "variabili_sistema");
        }
    }
}
