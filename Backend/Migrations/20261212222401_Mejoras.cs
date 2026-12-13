using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Liga_de_baloncesto.Migrations
{
    /// <inheritdoc />
    public partial class Mejoras : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Foto",
                table: "Jugadores",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Color",
                table: "Equipos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Latitud",
                table: "Equipos",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Logo",
                table: "Equipos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Longitud",
                table: "Equipos",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Pais",
                table: "Equipos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Provincia",
                table: "Equipos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Estadios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ubicacion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Capacidad = table.Column<int>(type: "int", nullable: false),
                    FechaFundacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Historia = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EstadioAnterior = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Foto = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estadios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Temporadas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Anio = table.Column<int>(type: "int", nullable: false),
                    EquipoId = table.Column<int>(type: "int", nullable: false),
                    Ganados = table.Column<int>(type: "int", nullable: false),
                    Perdidos = table.Column<int>(type: "int", nullable: false),
                    Campeon = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Temporadas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Temporadas_Equipos_EquipoId",
                        column: x => x.EquipoId,
                        principalTable: "Equipos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Temporadas_EquipoId",
                table: "Temporadas",
                column: "EquipoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Estadios");

            migrationBuilder.DropTable(
                name: "Temporadas");

            migrationBuilder.DropColumn(
                name: "Foto",
                table: "Jugadores");

            migrationBuilder.DropColumn(
                name: "Color",
                table: "Equipos");

            migrationBuilder.DropColumn(
                name: "Latitud",
                table: "Equipos");

            migrationBuilder.DropColumn(
                name: "Logo",
                table: "Equipos");

            migrationBuilder.DropColumn(
                name: "Longitud",
                table: "Equipos");

            migrationBuilder.DropColumn(
                name: "Pais",
                table: "Equipos");

            migrationBuilder.DropColumn(
                name: "Provincia",
                table: "Equipos");
        }
    }
}
