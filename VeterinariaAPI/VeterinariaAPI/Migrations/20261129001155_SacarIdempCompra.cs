using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinariaAPI.Migrations
{
    /// <inheritdoc />
    public partial class SacarIdempCompra : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Compra_Empleado",
                table: "compra");

            migrationBuilder.DropIndex(
                name: "FK_Compra_Empleado",
                table: "compra");

            migrationBuilder.DropColumn(
                name: "IdEmpleado",
                table: "compra");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdEmpleado",
                table: "compra",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "FK_Compra_Empleado",
                table: "compra",
                column: "IdEmpleado");

            migrationBuilder.AddForeignKey(
                name: "FK_Compra_Empleado",
                table: "compra",
                column: "IdEmpleado",
                principalTable: "empleado",
                principalColumn: "IdEmpleado");
        }
    }
}
