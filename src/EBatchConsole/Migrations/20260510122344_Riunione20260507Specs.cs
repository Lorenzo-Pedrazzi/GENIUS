using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EBatchConsole.Migrations
{
    /// <inheritdoc />
    public partial class Riunione20260507Specs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AssegnatoDa",
                table: "tickets",
                type: "character varying(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ContrattoId",
                table: "tickets",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Motivo",
                table: "tickets",
                type: "character varying(280)",
                maxLength: 280,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "TimerInCorso",
                table: "tickets",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "TimerInizio",
                table: "tickets",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "BloccoAttivato",
                table: "solleciti",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Causale",
                table: "solleciti",
                type: "character varying(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ClienteId",
                table: "solleciti",
                type: "character varying(8)",
                maxLength: 8,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "ImportoDovuto",
                table: "solleciti",
                type: "numeric(12,2)",
                precision: 12,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LivelloEscalation",
                table: "solleciti",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "solleciti",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TangenteSblocco",
                table: "solleciti",
                type: "numeric(12,2)",
                precision: 12,
                scale: 2,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TipoCanonico",
                table: "contratti",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AddColumn<string>(
                name: "AreaCartografica",
                table: "contratti",
                type: "character varying(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CanoneCartografico",
                table: "contratti",
                type: "numeric(12,2)",
                precision: 12,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ContrattoOrigineId",
                table: "contratti",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ScadenzaAperta",
                table: "contratti",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BloccatoAssistenza",
                table: "clienti",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "LivelloEscalationCorrente",
                table: "clienti",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "MotivoBloccoAssistenza",
                table: "clienti",
                type: "character varying(280)",
                maxLength: 280,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ticket_sessioni",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TicketId = table.Column<int>(type: "integer", nullable: false),
                    Tecnico = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Tipo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Inizio = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Fine = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Ore = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: true),
                    Descrizione = table.Column<string>(type: "character varying(280)", maxLength: 280, nullable: true),
                    InviataCartellino = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ticket_sessioni", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ticket_sessioni_tickets_TicketId",
                        column: x => x.TicketId,
                        principalTable: "tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_solleciti_ClienteId_LivelloEscalation",
                table: "solleciti",
                columns: new[] { "ClienteId", "LivelloEscalation" });

            migrationBuilder.CreateIndex(
                name: "IX_ticket_sessioni_TicketId_Inizio",
                table: "ticket_sessioni",
                columns: new[] { "TicketId", "Inizio" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ticket_sessioni");

            migrationBuilder.DropIndex(
                name: "IX_solleciti_ClienteId_LivelloEscalation",
                table: "solleciti");

            migrationBuilder.DropColumn(
                name: "AssegnatoDa",
                table: "tickets");

            migrationBuilder.DropColumn(
                name: "ContrattoId",
                table: "tickets");

            migrationBuilder.DropColumn(
                name: "Motivo",
                table: "tickets");

            migrationBuilder.DropColumn(
                name: "TimerInCorso",
                table: "tickets");

            migrationBuilder.DropColumn(
                name: "TimerInizio",
                table: "tickets");

            migrationBuilder.DropColumn(
                name: "BloccoAttivato",
                table: "solleciti");

            migrationBuilder.DropColumn(
                name: "Causale",
                table: "solleciti");

            migrationBuilder.DropColumn(
                name: "ClienteId",
                table: "solleciti");

            migrationBuilder.DropColumn(
                name: "ImportoDovuto",
                table: "solleciti");

            migrationBuilder.DropColumn(
                name: "LivelloEscalation",
                table: "solleciti");

            migrationBuilder.DropColumn(
                name: "Note",
                table: "solleciti");

            migrationBuilder.DropColumn(
                name: "TangenteSblocco",
                table: "solleciti");

            migrationBuilder.DropColumn(
                name: "AreaCartografica",
                table: "contratti");

            migrationBuilder.DropColumn(
                name: "CanoneCartografico",
                table: "contratti");

            migrationBuilder.DropColumn(
                name: "ContrattoOrigineId",
                table: "contratti");

            migrationBuilder.DropColumn(
                name: "ScadenzaAperta",
                table: "contratti");

            migrationBuilder.DropColumn(
                name: "BloccatoAssistenza",
                table: "clienti");

            migrationBuilder.DropColumn(
                name: "LivelloEscalationCorrente",
                table: "clienti");

            migrationBuilder.DropColumn(
                name: "MotivoBloccoAssistenza",
                table: "clienti");

            migrationBuilder.AlterColumn<string>(
                name: "TipoCanonico",
                table: "contratti",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30);
        }
    }
}
