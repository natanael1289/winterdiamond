using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinariaAPI.Migrations
{
    /// <inheritdoc />
    public partial class EliminarEmpleadoVenta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Venta_Empleado",
                table: "venta");

            migrationBuilder.DropIndex(
                name: "FK_Venta_Empleado",
                table: "venta");

            migrationBuilder.DropColumn(
                name: "IdEmpleado",
                table: "venta");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdEmpleado",
                table: "venta",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "FK_Venta_Empleado",
                table: "venta",
                column: "IdEmpleado");

            migrationBuilder.AddForeignKey(
                name: "FK_Venta_Empleado",
                table: "venta",
                column: "IdEmpleado",
                principalTable: "empleado",
                principalColumn: "IdEmpleado");
        }
    }
}
