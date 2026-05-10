using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EBatchConsole.Migrations
{
    /// <inheritdoc />
    public partial class AddBloccoClienteAndApiSession : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SessioneAttivaJti",
                table: "licenze",
                type: "character varying(60)",
                maxLength: 60,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SessioneInizioUtc",
                table: "licenze",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SessioneScadeIl",
                table: "licenze",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Bloccato",
                table: "clienti",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "MotivoBlocco",
                table: "clienti",
                type: "character varying(280)",
                maxLength: 280,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SessioneAttivaJti",
                table: "licenze");

            migrationBuilder.DropColumn(
                name: "SessioneInizioUtc",
                table: "licenze");

            migrationBuilder.DropColumn(
                name: "SessioneScadeIl",
                table: "licenze");

            migrationBuilder.DropColumn(
                name: "Bloccato",
                table: "clienti");

            migrationBuilder.DropColumn(
                name: "MotivoBlocco",
                table: "clienti");
        }
    }
}
