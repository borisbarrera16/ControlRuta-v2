using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ControlRuta.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CatalogosIniciales : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Rutas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Codigo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rutas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Micros",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RutaId = table.Column<Guid>(type: "uuid", nullable: false),
                    Placa = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Alias = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Micros", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Micros_Rutas_RutaId",
                        column: x => x.RutaId,
                        principalTable: "Rutas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Micros_Placa",
                table: "Micros",
                column: "Placa",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Micros_RutaId",
                table: "Micros",
                column: "RutaId");

            migrationBuilder.CreateIndex(
                name: "IX_Rutas_Codigo",
                table: "Rutas",
                column: "Codigo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Micros");

            migrationBuilder.DropTable(
                name: "Rutas");
        }
    }
}
