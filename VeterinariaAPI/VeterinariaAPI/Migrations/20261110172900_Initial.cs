using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace VeterinariaAPI.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "categoriaproducto",
                columns: table => new
                {
                    IdCategoria = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdCategoria);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "cliente",
                columns: table => new
                {
                    IdCliente = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    SegundoNombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    Apellido = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    SegundoApellido = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    Documento = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
                    Telefono = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    Mail = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true),
                    Direccion = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    Puntos = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdCliente);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "empleado",
                columns: table => new
                {
                    IdEmpleado = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Apellido = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Documento = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
                    Telefono = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    Mail = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true),
                    Cargo = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdEmpleado);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "gasto",
                columns: table => new
                {
                    IdGasto = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Fecha = table.Column<DateTime>(type: "date", nullable: false),
                    Concepto = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    Importe = table.Column<decimal>(type: "decimal(10,2)", precision: 10, nullable: false),
                    TipoGasto = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdGasto);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "proveedor",
                columns: table => new
                {
                    IdProveedor = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    Telefono = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true),
                    Mail = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true),
                    Direccion = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdProveedor);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "servicio",
                columns: table => new
                {
                    IdServicio = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true),
                    Precio = table.Column<decimal>(type: "decimal(10,2)", precision: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdServicio);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "tipoconsulta",
                columns: table => new
                {
                    IdTipoConsulta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true),
                    Precio = table.Column<decimal>(type: "decimal(10,2)", precision: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdTipoConsulta);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "vacuna",
                columns: table => new
                {
                    IdVacuna = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true),
                    DuracionMeses = table.Column<int>(type: "int", nullable: true),
                    Precio = table.Column<decimal>(type: "decimal(10,2)", precision: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdVacuna);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "producto",
                columns: table => new
                {
                    IdProducto = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    Descripcion = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true),
                    CostoCompra = table.Column<decimal>(type: "decimal(10,2)", precision: 10, nullable: false),
                    PrecioVenta = table.Column<decimal>(type: "decimal(10,2)", precision: 10, nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    StockMinimo = table.Column<int>(type: "int", nullable: false),
                    IdCategoria = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdProducto);
                    table.ForeignKey(
                        name: "FK_Producto_Categoria",
                        column: x => x.IdCategoria,
                        principalTable: "categoriaproducto",
                        principalColumn: "IdCategoria");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "carrito",
                columns: table => new
                {
                    IdCarrito = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    IdCliente = table.Column<int>(type: "int", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdCarrito);
                    table.ForeignKey(
                        name: "FK_Carrito_Cliente",
                        column: x => x.IdCliente,
                        principalTable: "cliente",
                        principalColumn: "IdCliente");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "mascota",
                columns: table => new
                {
                    IdMascota = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Especie = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    Raza = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    Sexo = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
                    FechaNacimiento = table.Column<DateTime>(type: "date", nullable: true),
                    Peso = table.Column<decimal>(type: "decimal(6,2)", precision: 6, nullable: true),
                    Observaciones = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true),
                    IdCliente = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdMascota);
                    table.ForeignKey(
                        name: "FK_Mascota_Cliente",
                        column: x => x.IdCliente,
                        principalTable: "cliente",
                        principalColumn: "IdCliente");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "contratacion",
                columns: table => new
                {
                    IdContratacion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    IdEmpleado = table.Column<int>(type: "int", nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "date", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "date", nullable: true),
                    Sueldo = table.Column<decimal>(type: "decimal(10,2)", precision: 10, nullable: false),
                    TipoContrato = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdContratacion);
                    table.ForeignKey(
                        name: "FK_Contratacion_Empleado",
                        column: x => x.IdEmpleado,
                        principalTable: "empleado",
                        principalColumn: "IdEmpleado");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "usuario",
                columns: table => new
                {
                    IdUsuario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    NombreUsuario = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false),
                    Rol = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    IdCliente = table.Column<int>(type: "int", nullable: true),
                    IdEmpleado = table.Column<int>(type: "int", nullable: true),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValueSql: "'1'")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdUsuario);
                    table.ForeignKey(
                        name: "FK_Usuario_Cliente",
                        column: x => x.IdCliente,
                        principalTable: "cliente",
                        principalColumn: "IdCliente");
                    table.ForeignKey(
                        name: "FK_Usuario_Empleado",
                        column: x => x.IdEmpleado,
                        principalTable: "empleado",
                        principalColumn: "IdEmpleado");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "venta",
                columns: table => new
                {
                    IdVenta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Fecha = table.Column<DateTime>(type: "datetime", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(10,2)", precision: 10, nullable: false),
                    IdCliente = table.Column<int>(type: "int", nullable: true),
                    IdEmpleado = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdVenta);
                    table.ForeignKey(
                        name: "FK_Venta_Cliente",
                        column: x => x.IdCliente,
                        principalTable: "cliente",
                        principalColumn: "IdCliente");
                    table.ForeignKey(
                        name: "FK_Venta_Empleado",
                        column: x => x.IdEmpleado,
                        principalTable: "empleado",
                        principalColumn: "IdEmpleado");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "veterinario",
                columns: table => new
                {
                    IdEmpleado = table.Column<int>(type: "int", nullable: false),
                    Especialidad = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    Matricula = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdEmpleado);
                    table.ForeignKey(
                        name: "FK_Veterinario_Empleado",
                        column: x => x.IdEmpleado,
                        principalTable: "empleado",
                        principalColumn: "IdEmpleado");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "compra",
                columns: table => new
                {
                    IdCompra = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Fecha = table.Column<DateTime>(type: "date", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(10,2)", precision: 10, nullable: false),
                    IdProveedor = table.Column<int>(type: "int", nullable: false),
                    IdEmpleado = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdCompra);
                    table.ForeignKey(
                        name: "FK_Compra_Empleado",
                        column: x => x.IdEmpleado,
                        principalTable: "empleado",
                        principalColumn: "IdEmpleado");
                    table.ForeignKey(
                        name: "FK_Compra_Proveedor",
                        column: x => x.IdProveedor,
                        principalTable: "proveedor",
                        principalColumn: "IdProveedor");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "favorito",
                columns: table => new
                {
                    IdFavorito = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    IdCliente = table.Column<int>(type: "int", nullable: false),
                    IdProducto = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdFavorito);
                    table.ForeignKey(
                        name: "FK_Favorito_Cliente",
                        column: x => x.IdCliente,
                        principalTable: "cliente",
                        principalColumn: "IdCliente");
                    table.ForeignKey(
                        name: "FK_Favorito_Producto",
                        column: x => x.IdProducto,
                        principalTable: "producto",
                        principalColumn: "IdProducto");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "detallecarrito",
                columns: table => new
                {
                    IdDetalleCarrito = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    IdCarrito = table.Column<int>(type: "int", nullable: false),
                    IdProducto = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false, defaultValueSql: "'1'")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdDetalleCarrito);
                    table.ForeignKey(
                        name: "FK_DetalleCarrito_Carrito",
                        column: x => x.IdCarrito,
                        principalTable: "carrito",
                        principalColumn: "IdCarrito");
                    table.ForeignKey(
                        name: "FK_DetalleCarrito_Producto",
                        column: x => x.IdProducto,
                        principalTable: "producto",
                        principalColumn: "IdProducto");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "serviciomascota",
                columns: table => new
                {
                    IdServicioMascota = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Fecha = table.Column<DateTime>(type: "date", nullable: false),
                    Precio = table.Column<decimal>(type: "decimal(10,2)", precision: 10, nullable: false),
                    Observaciones = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true),
                    IdMascota = table.Column<int>(type: "int", nullable: false),
                    IdServicio = table.Column<int>(type: "int", nullable: false),
                    IdEmpleado = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdServicioMascota);
                    table.ForeignKey(
                        name: "FK_ServicioMascota_Empleado",
                        column: x => x.IdEmpleado,
                        principalTable: "empleado",
                        principalColumn: "IdEmpleado");
                    table.ForeignKey(
                        name: "FK_ServicioMascota_Mascota",
                        column: x => x.IdMascota,
                        principalTable: "mascota",
                        principalColumn: "IdMascota");
                    table.ForeignKey(
                        name: "FK_ServicioMascota_Servicio",
                        column: x => x.IdServicio,
                        principalTable: "servicio",
                        principalColumn: "IdServicio");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "detalleventa",
                columns: table => new
                {
                    IdDetalleVenta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    IdVenta = table.Column<int>(type: "int", nullable: false),
                    IdProducto = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    PrecioVenta = table.Column<decimal>(type: "decimal(10,2)", precision: 10, nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(10,2)", precision: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdDetalleVenta);
                    table.ForeignKey(
                        name: "FK_DetalleVenta_Producto",
                        column: x => x.IdProducto,
                        principalTable: "producto",
                        principalColumn: "IdProducto");
                    table.ForeignKey(
                        name: "FK_DetalleVenta_Venta",
                        column: x => x.IdVenta,
                        principalTable: "venta",
                        principalColumn: "IdVenta");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "turno",
                columns: table => new
                {
                    IdTurno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Fecha = table.Column<DateTime>(type: "date", nullable: false),
                    Hora = table.Column<TimeSpan>(type: "time", nullable: false),
                    Estado = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    TipoTurno = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    Motivo = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true),
                    IdMascota = table.Column<int>(type: "int", nullable: false),
                    IdServicio = table.Column<int>(type: "int", nullable: true),
                    IdVeterinario = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdTurno);
                    table.ForeignKey(
                        name: "FK_Turno_Mascota",
                        column: x => x.IdMascota,
                        principalTable: "mascota",
                        principalColumn: "IdMascota");
                    table.ForeignKey(
                        name: "FK_Turno_Veterinario",
                        column: x => x.IdVeterinario,
                        principalTable: "veterinario",
                        principalColumn: "IdEmpleado");
                    table.ForeignKey(
                        name: "FK_turno_servicio_IdServicio",
                        column: x => x.IdServicio,
                        principalTable: "servicio",
                        principalColumn: "IdServicio");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "vacunacion",
                columns: table => new
                {
                    IdVacunacion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Fecha = table.Column<DateTime>(type: "date", nullable: false),
                    ProximaFecha = table.Column<DateTime>(type: "date", nullable: true),
                    Precio = table.Column<decimal>(type: "decimal(10,2)", precision: 10, nullable: false),
                    Observaciones = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true),
                    IdMascota = table.Column<int>(type: "int", nullable: false),
                    IdVacuna = table.Column<int>(type: "int", nullable: false),
                    IdVeterinario = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdVacunacion);
                    table.ForeignKey(
                        name: "FK_Vacunacion_Mascota",
                        column: x => x.IdMascota,
                        principalTable: "mascota",
                        principalColumn: "IdMascota");
                    table.ForeignKey(
                        name: "FK_Vacunacion_Vacuna",
                        column: x => x.IdVacuna,
                        principalTable: "vacuna",
                        principalColumn: "IdVacuna");
                    table.ForeignKey(
                        name: "FK_Vacunacion_Veterinario",
                        column: x => x.IdVeterinario,
                        principalTable: "veterinario",
                        principalColumn: "IdEmpleado");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "detallecompra",
                columns: table => new
                {
                    IdDetalleCompra = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    IdCompra = table.Column<int>(type: "int", nullable: false),
                    IdProducto = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    PrecioCompra = table.Column<decimal>(type: "decimal(10,2)", precision: 10, nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(10,2)", precision: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdDetalleCompra);
                    table.ForeignKey(
                        name: "FK_DetalleCompra_Compra",
                        column: x => x.IdCompra,
                        principalTable: "compra",
                        principalColumn: "IdCompra");
                    table.ForeignKey(
                        name: "FK_DetalleCompra_Producto",
                        column: x => x.IdProducto,
                        principalTable: "producto",
                        principalColumn: "IdProducto");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "consulta",
                columns: table => new
                {
                    IdConsulta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Fecha = table.Column<DateTime>(type: "date", nullable: false),
                    Motivo = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true),
                    Diagnostico = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true),
                    Tratamiento = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true),
                    Observaciones = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true),
                    Precio = table.Column<decimal>(type: "decimal(10,2)", precision: 10, nullable: false),
                    IdMascota = table.Column<int>(type: "int", nullable: false),
                    IdVeterinario = table.Column<int>(type: "int", nullable: false),
                    IdTipoConsulta = table.Column<int>(type: "int", nullable: false),
                    IdTurno = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdConsulta);
                    table.ForeignKey(
                        name: "FK_Consulta_Mascota",
                        column: x => x.IdMascota,
                        principalTable: "mascota",
                        principalColumn: "IdMascota");
                    table.ForeignKey(
                        name: "FK_Consulta_TipoConsulta",
                        column: x => x.IdTipoConsulta,
                        principalTable: "tipoconsulta",
                        principalColumn: "IdTipoConsulta");
                    table.ForeignKey(
                        name: "FK_Consulta_Turno",
                        column: x => x.IdTurno,
                        principalTable: "turno",
                        principalColumn: "IdTurno");
                    table.ForeignKey(
                        name: "FK_Consulta_Veterinario",
                        column: x => x.IdVeterinario,
                        principalTable: "veterinario",
                        principalColumn: "IdEmpleado");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "receta",
                columns: table => new
                {
                    IdReceta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Fecha = table.Column<DateTime>(type: "date", nullable: false),
                    Indicaciones = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true),
                    IdConsulta = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdReceta);
                    table.ForeignKey(
                        name: "FK_Receta_Consulta",
                        column: x => x.IdConsulta,
                        principalTable: "consulta",
                        principalColumn: "IdConsulta");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "resena",
                columns: table => new
                {
                    IdResena = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    IdCliente = table.Column<int>(type: "int", nullable: false),
                    IdServicioMascota = table.Column<int>(type: "int", nullable: true),
                    IdConsulta = table.Column<int>(type: "int", nullable: true),
                    Calificacion = table.Column<int>(type: "int", nullable: false),
                    Comentario = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true),
                    Fecha = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdResena);
                    table.ForeignKey(
                        name: "FK_Resena_Cliente",
                        column: x => x.IdCliente,
                        principalTable: "cliente",
                        principalColumn: "IdCliente");
                    table.ForeignKey(
                        name: "FK_Resena_Consulta",
                        column: x => x.IdConsulta,
                        principalTable: "consulta",
                        principalColumn: "IdConsulta");
                    table.ForeignKey(
                        name: "FK_Resena_Servicio",
                        column: x => x.IdServicioMascota,
                        principalTable: "serviciomascota",
                        principalColumn: "IdServicioMascota");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "detallereceta",
                columns: table => new
                {
                    IdDetalleReceta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    IdReceta = table.Column<int>(type: "int", nullable: false),
                    IdProducto = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    Dosis = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    Frecuencia = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    Duracion = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.IdDetalleReceta);
                    table.ForeignKey(
                        name: "FK_DetalleReceta_Producto",
                        column: x => x.IdProducto,
                        principalTable: "producto",
                        principalColumn: "IdProducto");
                    table.ForeignKey(
                        name: "FK_DetalleReceta_Receta",
                        column: x => x.IdReceta,
                        principalTable: "receta",
                        principalColumn: "IdReceta");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IdCliente",
                table: "carrito",
                column: "IdCliente",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "Documento",
                table: "cliente",
                column: "Documento",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "FK_Compra_Empleado",
                table: "compra",
                column: "IdEmpleado");

            migrationBuilder.CreateIndex(
                name: "FK_Compra_Proveedor",
                table: "compra",
                column: "IdProveedor");

            migrationBuilder.CreateIndex(
                name: "FK_Consulta_Mascota",
                table: "consulta",
                column: "IdMascota");

            migrationBuilder.CreateIndex(
                name: "FK_Consulta_TipoConsulta",
                table: "consulta",
                column: "IdTipoConsulta");

            migrationBuilder.CreateIndex(
                name: "FK_Consulta_Turno",
                table: "consulta",
                column: "IdTurno");

            migrationBuilder.CreateIndex(
                name: "FK_Consulta_Veterinario",
                table: "consulta",
                column: "IdVeterinario");

            migrationBuilder.CreateIndex(
                name: "FK_Contratacion_Empleado",
                table: "contratacion",
                column: "IdEmpleado");

            migrationBuilder.CreateIndex(
                name: "FK_DetalleCarrito_Producto",
                table: "detallecarrito",
                column: "IdProducto");

            migrationBuilder.CreateIndex(
                name: "UQ_DetalleCarrito",
                table: "detallecarrito",
                columns: new[] { "IdCarrito", "IdProducto" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "FK_DetalleCompra_Compra",
                table: "detallecompra",
                column: "IdCompra");

            migrationBuilder.CreateIndex(
                name: "FK_DetalleCompra_Producto",
                table: "detallecompra",
                column: "IdProducto");

            migrationBuilder.CreateIndex(
                name: "FK_DetalleReceta_Producto",
                table: "detallereceta",
                column: "IdProducto");

            migrationBuilder.CreateIndex(
                name: "FK_DetalleReceta_Receta",
                table: "detallereceta",
                column: "IdReceta");

            migrationBuilder.CreateIndex(
                name: "FK_DetalleVenta_Producto",
                table: "detalleventa",
                column: "IdProducto");

            migrationBuilder.CreateIndex(
                name: "FK_DetalleVenta_Venta",
                table: "detalleventa",
                column: "IdVenta");

            migrationBuilder.CreateIndex(
                name: "Documento1",
                table: "empleado",
                column: "Documento",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "FK_Favorito_Producto",
                table: "favorito",
                column: "IdProducto");

            migrationBuilder.CreateIndex(
                name: "UQ_Favorito",
                table: "favorito",
                columns: new[] { "IdCliente", "IdProducto" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "FK_Mascota_Cliente",
                table: "mascota",
                column: "IdCliente");

            migrationBuilder.CreateIndex(
                name: "FK_Producto_Categoria",
                table: "producto",
                column: "IdCategoria");

            migrationBuilder.CreateIndex(
                name: "IdConsulta",
                table: "receta",
                column: "IdConsulta",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "FK_Resena_Cliente",
                table: "resena",
                column: "IdCliente");

            migrationBuilder.CreateIndex(
                name: "FK_Resena_Consulta",
                table: "resena",
                column: "IdConsulta");

            migrationBuilder.CreateIndex(
                name: "FK_Resena_Servicio",
                table: "resena",
                column: "IdServicioMascota");

            migrationBuilder.CreateIndex(
                name: "FK_ServicioMascota_Empleado",
                table: "serviciomascota",
                column: "IdEmpleado");

            migrationBuilder.CreateIndex(
                name: "FK_ServicioMascota_Mascota",
                table: "serviciomascota",
                column: "IdMascota");

            migrationBuilder.CreateIndex(
                name: "FK_ServicioMascota_Servicio",
                table: "serviciomascota",
                column: "IdServicio");

            migrationBuilder.CreateIndex(
                name: "FK_Turno_Mascota",
                table: "turno",
                column: "IdMascota");

            migrationBuilder.CreateIndex(
                name: "FK_Turno_Servicio",
                table: "turno",
                column: "IdServicio");

            migrationBuilder.CreateIndex(
                name: "FK_Turno_Veterinario",
                table: "turno",
                column: "IdVeterinario");

            migrationBuilder.CreateIndex(
                name: "IdCliente1",
                table: "usuario",
                column: "IdCliente",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IdEmpleado",
                table: "usuario",
                column: "IdEmpleado",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "NombreUsuario",
                table: "usuario",
                column: "NombreUsuario",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "FK_Vacunacion_Mascota",
                table: "vacunacion",
                column: "IdMascota");

            migrationBuilder.CreateIndex(
                name: "FK_Vacunacion_Vacuna",
                table: "vacunacion",
                column: "IdVacuna");

            migrationBuilder.CreateIndex(
                name: "FK_Vacunacion_Veterinario",
                table: "vacunacion",
                column: "IdVeterinario");

            migrationBuilder.CreateIndex(
                name: "FK_Venta_Cliente",
                table: "venta",
                column: "IdCliente");

            migrationBuilder.CreateIndex(
                name: "FK_Venta_Empleado",
                table: "venta",
                column: "IdEmpleado");

            migrationBuilder.CreateIndex(
                name: "Matricula",
                table: "veterinario",
                column: "Matricula",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "contratacion");

            migrationBuilder.DropTable(
                name: "detallecarrito");

            migrationBuilder.DropTable(
                name: "detallecompra");

            migrationBuilder.DropTable(
                name: "detallereceta");

            migrationBuilder.DropTable(
                name: "detalleventa");

            migrationBuilder.DropTable(
                name: "favorito");

            migrationBuilder.DropTable(
                name: "gasto");

            migrationBuilder.DropTable(
                name: "resena");

            migrationBuilder.DropTable(
                name: "usuario");

            migrationBuilder.DropTable(
                name: "vacunacion");

            migrationBuilder.DropTable(
                name: "carrito");

            migrationBuilder.DropTable(
                name: "compra");

            migrationBuilder.DropTable(
                name: "receta");

            migrationBuilder.DropTable(
                name: "venta");

            migrationBuilder.DropTable(
                name: "producto");

            migrationBuilder.DropTable(
                name: "serviciomascota");

            migrationBuilder.DropTable(
                name: "vacuna");

            migrationBuilder.DropTable(
                name: "proveedor");

            migrationBuilder.DropTable(
                name: "consulta");

            migrationBuilder.DropTable(
                name: "categoriaproducto");

            migrationBuilder.DropTable(
                name: "tipoconsulta");

            migrationBuilder.DropTable(
                name: "turno");

            migrationBuilder.DropTable(
                name: "mascota");

            migrationBuilder.DropTable(
                name: "veterinario");

            migrationBuilder.DropTable(
                name: "servicio");

            migrationBuilder.DropTable(
                name: "cliente");

            migrationBuilder.DropTable(
                name: "empleado");
        }
    }
}
