using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Data;

public partial class VeterinariaContext : DbContext
{
    public VeterinariaContext(DbContextOptions<VeterinariaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Carrito> Carrito { get; set; }

    public virtual DbSet<Categoriaproducto> Categoriaproducto { get; set; }

    public virtual DbSet<Cliente> Cliente { get; set; }

    public virtual DbSet<Compra> Compra { get; set; }

    public virtual DbSet<Consulta> Consulta { get; set; }

    public virtual DbSet<Contratacion> Contratacion { get; set; }

    public virtual DbSet<Detallecarrito> Detallecarrito { get; set; }

    public virtual DbSet<Detallecompra> Detallecompra { get; set; }

    public virtual DbSet<Detallereceta> Detallereceta { get; set; }

    public virtual DbSet<Detalleventa> Detalleventa { get; set; }

    public virtual DbSet<Empleado> Empleado { get; set; }

    public virtual DbSet<Cargo> Cargo { get; set; }

    public virtual DbSet<ChatMensaje> ChatMensaje { get; set; }

    public virtual DbSet<Favorito> Favorito { get; set; }

    public virtual DbSet<Gasto> Gasto { get; set; }

    public virtual DbSet<Mascota> Mascota { get; set; }

    public virtual DbSet<Pago> Pago { get; set; }

    public virtual DbSet<Producto> Producto { get; set; }

    public virtual DbSet<Proveedor> Proveedor { get; set; }

    public virtual DbSet<Receta> Receta { get; set; }

    public virtual DbSet<Resena> Resena { get; set; }

    public virtual DbSet<Servicio> Servicio { get; set; }

    public virtual DbSet<Serviciomascota> Serviciomascota { get; set; }

    public virtual DbSet<Tipoconsulta> Tipoconsulta { get; set; }

    public virtual DbSet<Turno> Turno { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    public virtual DbSet<Vacuna> Vacuna { get; set; }

    public virtual DbSet<Vacunacion> Vacunacion { get; set; }

    public virtual DbSet<Venta> Venta { get; set; }

    public virtual DbSet<Veterinario> Veterinario { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Carrito>(entity =>
        {
            entity.HasKey(e => e.IdCarrito).HasName("PRIMARY");

            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.IdClienteNavigation).WithOne(p => p.Carrito)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Carrito_Cliente");
        });

        modelBuilder.Entity<Categoriaproducto>(entity =>
        {
            entity.HasKey(e => e.IdCategoria).HasName("PRIMARY");
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.IdCliente).HasName("PRIMARY");
        });

        modelBuilder.Entity<Compra>(entity =>
        {
            entity.HasKey(e => e.IdCompra).HasName("PRIMARY");

            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.Compra)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Compra_Proveedor");
        });

        modelBuilder.Entity<Consulta>(entity =>
        {
            entity.HasKey(e => e.IdConsulta).HasName("PRIMARY");

            entity.HasOne(d => d.IdMascotaNavigation).WithMany(p => p.Consulta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Consulta_Mascota");

            entity.HasOne(d => d.IdTipoConsultaNavigation).WithMany(p => p.Consulta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Consulta_TipoConsulta");

            entity.HasOne(d => d.IdTurnoNavigation).WithMany(p => p.Consulta).HasConstraintName("FK_Consulta_Turno");

            entity.HasOne(d => d.IdVeterinarioNavigation).WithMany(p => p.Consulta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Consulta_Veterinario");
        });

        modelBuilder.Entity<Contratacion>(entity =>
        {
            entity.HasKey(e => e.IdContratacion).HasName("PRIMARY");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.Contratacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Contratacion_Empleado");
        });

        modelBuilder.Entity<Detallecarrito>(entity =>
        {
            entity.HasKey(e => e.IdDetalleCarrito).HasName("PRIMARY");

            entity.Property(e => e.Cantidad).HasDefaultValueSql("'1'");

            entity.HasOne(d => d.IdCarritoNavigation).WithMany(p => p.Detallecarrito)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleCarrito_Carrito");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.Detallecarrito)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleCarrito_Producto");
        });

        modelBuilder.Entity<Detallecompra>(entity =>
        {
            entity.HasKey(e => e.IdDetalleCompra).HasName("PRIMARY");

            entity.HasOne(d => d.IdCompraNavigation).WithMany(p => p.Detallecompra)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleCompra_Compra");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.Detallecompra)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleCompra_Producto");
        });

        modelBuilder.Entity<Detallereceta>(entity =>
        {
            entity.HasKey(e => e.IdDetalleReceta).HasName("PRIMARY");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.Detallereceta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleReceta_Producto");

            entity.HasOne(d => d.IdRecetaNavigation).WithMany(p => p.Detallereceta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleReceta_Receta");
        });

        modelBuilder.Entity<Detalleventa>(entity =>
        {
            entity.HasKey(e => e.IdDetalleVenta).HasName("PRIMARY");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.Detalleventa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleVenta_Producto");

            entity.HasOne(d => d.IdVentaNavigation).WithMany(p => p.Detalleventa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleVenta_Venta");
        });

        modelBuilder.Entity<Cargo>(entity =>
        {
            entity.HasKey(c => c.IdCargo);
            entity.HasAlternateKey(c => c.Nombre).HasName("UQ_Cargo_Nombre");
        });

        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasKey(e => e.IdEmpleado).HasName("PRIMARY");
            entity.HasOne<Cargo>()
                .WithMany(c => c.Empleados)
                .HasForeignKey(e => e.Cargo)
                .HasPrincipalKey(c => c.Nombre)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Empleado_Cargo");
        });

        modelBuilder.Entity<Favorito>(entity =>
        {
            entity.HasKey(e => e.IdFavorito).HasName("PRIMARY");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Favorito)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Favorito_Cliente");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.Favorito)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Favorito_Producto");
        });

        modelBuilder.Entity<Gasto>(entity =>
        {
            entity.HasKey(e => e.IdGasto).HasName("PRIMARY");
        });

        modelBuilder.Entity<Mascota>(entity =>
        {
            entity.HasKey(e => e.IdMascota).HasName("PRIMARY");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Mascota)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Mascota_Cliente");
        });

        modelBuilder.Entity<Pago>(entity =>
        {
            entity.HasKey(e => e.IdPago).HasName("PRIMARY");

            entity.Property(e => e.Origen).HasDefaultValueSql("'CARRITO'");
            entity.Property(e => e.Moneda).HasDefaultValueSql("'UYU'");
            entity.Property(e => e.Estado).HasDefaultValueSql("'PENDIENTE'");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.IdProducto).HasName("PRIMARY");

            entity.Property(e => e.StockMinimo).HasDefaultValue(5);
            entity.Property(e => e.DiasEntregaProveedor).HasDefaultValue(3);

            entity.HasOne(d => d.IdCategoriaNavigation).WithMany(p => p.Producto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Producto_Categoria");
        });

        modelBuilder.Entity<Proveedor>(entity =>
        {
            entity.HasKey(e => e.IdProveedor).HasName("PRIMARY");
        });

        modelBuilder.Entity<Receta>(entity =>
        {
            entity.HasKey(e => e.IdReceta).HasName("PRIMARY");

            entity.HasOne(d => d.IdConsultaNavigation).WithOne(p => p.Receta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Receta_Consulta");
        });

        modelBuilder.Entity<Resena>(entity =>
        {
            entity.HasKey(e => e.IdResena).HasName("PRIMARY");

            entity.Property(e => e.Fecha).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Resena)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Resena_Cliente");

            entity.HasOne(d => d.IdConsultaNavigation).WithMany(p => p.Resena).HasConstraintName("FK_Resena_Consulta");

            entity.HasOne(d => d.IdServicioMascotaNavigation).WithMany(p => p.Resena).HasConstraintName("FK_Resena_Servicio");
        });

        modelBuilder.Entity<Servicio>(entity =>
        {
            entity.HasKey(e => e.IdServicio).HasName("PRIMARY");
        });

        modelBuilder.Entity<Serviciomascota>(entity =>
        {
            entity.HasKey(e => e.IdServicioMascota).HasName("PRIMARY");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.Serviciomascota)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ServicioMascota_Empleado");

            entity.HasOne(d => d.IdMascotaNavigation).WithMany(p => p.Serviciomascota)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ServicioMascota_Mascota");

            entity.HasOne(d => d.IdServicioNavigation).WithMany(p => p.Serviciomascota)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ServicioMascota_Servicio");
        });

        modelBuilder.Entity<Tipoconsulta>(entity =>
        {
            entity.HasKey(e => e.IdTipoConsulta).HasName("PRIMARY");
        });

        modelBuilder.Entity<Turno>(entity =>
        {
            entity.HasKey(e => e.IdTurno).HasName("PRIMARY");

            entity.HasOne(d => d.IdMascotaNavigation).WithMany(p => p.Turno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Turno_Mascota");

            entity.HasOne(d => d.IdVeterinarioNavigation).WithMany(p => p.Turno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Turno_Veterinario");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PRIMARY");

            entity.Property(e => e.Activo)
                .HasDefaultValueSql("'1'")
                .HasSentinel(true);

            entity.HasOne(d => d.IdClienteNavigation).WithOne(p => p.Usuario).HasConstraintName("FK_Usuario_Cliente");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithOne(p => p.Usuario).HasConstraintName("FK_Usuario_Empleado");
        });

        modelBuilder.Entity<Vacuna>(entity =>
        {
            entity.HasKey(e => e.IdVacuna).HasName("PRIMARY");
        });

        modelBuilder.Entity<Vacunacion>(entity =>
        {
            entity.HasKey(e => e.IdVacunacion).HasName("PRIMARY");

            entity.HasOne(d => d.IdMascotaNavigation).WithMany(p => p.Vacunacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Vacunacion_Mascota");

            entity.HasOne(d => d.IdVacunaNavigation).WithMany(p => p.Vacunacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Vacunacion_Vacuna");
        });

        modelBuilder.Entity<Venta>(entity =>
        {
            entity.HasKey(e => e.IdVenta).HasName("PRIMARY");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Venta).HasConstraintName("FK_Venta_Cliente");
        });

        modelBuilder.Entity<Veterinario>(entity =>
        {
            entity.HasKey(e => e.IdEmpleado).HasName("PRIMARY");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithOne(p => p.Veterinario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Veterinario_Empleado");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
