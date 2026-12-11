using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace VeterinariaAPI.Migrations
{
    /// <inheritdoc />
    public partial class AgregarTipoDocumentoCliente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DiasEntregaProveedor",
                table: "producto",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StockMinimo",
                table: "producto",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Documento",
                table: "cliente",
                type: "varchar(40)",
                maxLength: 40,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TipoDocumento",
                table: "cliente",
                type: "varchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "pago",
                columns: table => new
                {
                    IdPago = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    IdCliente = table.Column<int>(type: "int", nullable: false),
                    IdVenta = table.Column<int>(type: "int", nullable: true),
                    Origen = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false, defaultValueSql: "'CARRITO'"),
                    MercadoPagoOrderId = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    Referencia = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    IdempotencyKey = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Monto = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Moneda = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false, defaultValueSql: "'UYU'"),
                    Estado = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false, defaultValueSql: "'PENDIENTE'"),
                    EstadoMercadoPago = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    EstadoDetalle = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true),
                    ItemsJson = table.Column<string>(type: "longtext", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    FechaActualizacion = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdPago);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "FK_Pago_Cliente",
                table: "pago",
                column: "IdCliente");

            migrationBuilder.CreateIndex(
                name: "FK_Pago_Venta",
                table: "pago",
                column: "IdVenta");

            migrationBuilder.CreateIndex(
                name: "UQ_Pago_MercadoPagoOrderId",
                table: "pago",
                column: "MercadoPagoOrderId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "pago");

            migrationBuilder.DropColumn(
                name: "DiasEntregaProveedor",
                table: "producto");

            migrationBuilder.DropColumn(
                name: "StockMinimo",
                table: "producto");

            migrationBuilder.DropColumn(
                name: "TipoDocumento",
                table: "cliente");

            migrationBuilder.AlterColumn<string>(
                name: "Documento",
                table: "cliente",
                type: "varchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(40)",
                oldMaxLength: 40,
                oldNullable: true);
        }
    }
}
