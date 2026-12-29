using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Raf.Migrations
{
    /// <inheritdoc />
    public partial class AddTakipSistemi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Takipler",
                columns: table => new
                {
                    TakipEdenId = table.Column<string>(type: "text", nullable: false),
                    TakipEdilenId = table.Column<string>(type: "text", nullable: false),
                    Tarih = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Takipler", x => new { x.TakipEdenId, x.TakipEdilenId });
                    table.ForeignKey(
                        name: "FK_Takipler_Kullanicilar_TakipEdenId",
                        column: x => x.TakipEdenId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Takipler_Kullanicilar_TakipEdilenId",
                        column: x => x.TakipEdilenId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Takipler_TakipEdilenId",
                table: "Takipler",
                column: "TakipEdilenId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Takipler");
        }
    }
}
