using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinariaAPI.Migrations
{
    /// <inheritdoc />
    public partial class CambiarVacunacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vacunacion_Veterinario",
                table: "vacunacion");

            migrationBuilder.DropIndex(
                name: "FK_Vacunacion_Veterinario",
                table: "vacunacion");

            migrationBuilder.DropColumn(
                name: "IdVeterinario",
                table: "vacunacion");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdVeterinario",
                table: "vacunacion",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "FK_Vacunacion_Veterinario",
                table: "vacunacion",
                column: "IdVeterinario");

            migrationBuilder.AddForeignKey(
                name: "FK_Vacunacion_Veterinario",
                table: "vacunacion",
                column: "IdVeterinario",
                principalTable: "veterinario",
                principalColumn: "IdEmpleado");
        }
    }
}
