using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EBatchConsole.Migrations
{
    /// <inheritdoc />
    public partial class AddPagineAndTabs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "pagine",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OwnerId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    ParentId = table.Column<int>(type: "integer", nullable: true),
                    IsCartella = table.Column<bool>(type: "boolean", nullable: false),
                    Titolo = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Icona = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    Ordine = table.Column<int>(type: "integer", nullable: false),
                    ContentJson = table.Column<string>(type: "jsonb", nullable: true),
                    CreatoIl = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModificatoIl = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pagine", x => x.Id);
                    table.ForeignKey(
                        name: "FK_pagine_pagine_ParentId",
                        column: x => x.ParentId,
                        principalTable: "pagine",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_tabs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OwnerId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    Route = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Titolo = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Icona = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    Ordine = table.Column<int>(type: "integer", nullable: false),
                    Attivo = table.Column<bool>(type: "boolean", nullable: false),
                    ApertoIl = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_tabs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_pagine_OwnerId_ParentId_Ordine",
                table: "pagine",
                columns: new[] { "OwnerId", "ParentId", "Ordine" });

            migrationBuilder.CreateIndex(
                name: "IX_pagine_ParentId",
                table: "pagine",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_user_tabs_OwnerId_Ordine",
                table: "user_tabs",
                columns: new[] { "OwnerId", "Ordine" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "pagine");

            migrationBuilder.DropTable(
                name: "user_tabs");
        }
    }
}
