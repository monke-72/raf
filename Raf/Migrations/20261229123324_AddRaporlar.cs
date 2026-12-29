using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Raf.Migrations
{
    /// <inheritdoc />
    public partial class AddRaporlar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Raporlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IncelemeId = table.Column<int>(type: "integer", nullable: false),
                    RaporlayanId = table.Column<string>(type: "text", nullable: false),
                    Sebep = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Durum = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Tarih = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Raporlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Raporlar_Incelemeler_IncelemeId",
                        column: x => x.IncelemeId,
                        principalTable: "Incelemeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Raporlar_Kullanicilar_RaporlayanId",
                        column: x => x.RaporlayanId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Raporlar_IncelemeId_RaporlayanId",
                table: "Raporlar",
                columns: new[] { "IncelemeId", "RaporlayanId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Raporlar_RaporlayanId",
                table: "Raporlar",
                column: "RaporlayanId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Raporlar");
        }
    }
}
