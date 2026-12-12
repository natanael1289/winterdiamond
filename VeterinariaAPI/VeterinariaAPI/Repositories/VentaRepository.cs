using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Venta;
using VeterinariaAPI.Models;
using System.Data;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Repositories
{
    public class VentaRepository : IVentaRepository
    {
        private readonly VeterinariaContext _context;

        public VentaRepository(VeterinariaContext context)
        {
            _context = context;
        }

        public async Task<List<VentaResponseDTO>> GetAll()
        {
            return await _context.Venta
                .Select(v => new VentaResponseDTO
                {
                    IdVenta = v.IdVenta,
                    Fecha = v.Fecha,
                    Total = v.Total,
                    IdCliente = v.IdCliente,
                    NombreCliente = v.IdClienteNavigation == null
                        ? null
                        : v.IdClienteNavigation.Nombre + " "
                            + v.IdClienteNavigation.Apellido
                })
                .ToListAsync();
        }

        public async Task<PaginaResultadoDTO<VentaResponseDTO>> BuscarAsync(
            string? cliente,
            DateTime? fechaDesde,
            DateTime? fechaHasta,
            int pagina,
            int tamano)
        {
            IQueryable<Venta> query = _context.Venta.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(cliente))
            {
                var texto = cliente.Trim();

                query = query.Where(v =>
                    v.IdClienteNavigation != null &&
                    (v.IdClienteNavigation.Nombre + " " +
                        v.IdClienteNavigation.Apellido).Contains(texto));
            }

            if (fechaDesde.HasValue)
            {
                var desde = fechaDesde.Value.Date;

                query = query.Where(v => v.Fecha >= desde);
            }

            if (fechaHasta.HasValue)
            {
                var hasta = fechaHasta.Value.Date.AddDays(1);

                query = query.Where(v => v.Fecha < hasta);
            }

            return await Paginacion.PaginarAsync(
                query
                    .OrderByDescending(v => v.Fecha)
                    .ThenByDescending(v => v.IdVenta)
                    .Select(v => new VentaResponseDTO
                    {
                        IdVenta = v.IdVenta,
                        Fecha = v.Fecha,
                        Total = v.Total,
                        IdCliente = v.IdCliente,
                        NombreCliente = v.IdClienteNavigation == null
                            ? null
                            : v.IdClienteNavigation.Nombre + " " +
                                v.IdClienteNavigation.Apellido
                    }),
                pagina,
                tamano);
        }

        public async Task<VentaResponseDTO?> GetById(int id)
        {
            return await _context.Venta
                .Where(v => v.IdVenta == id)
                .Select(v => new VentaResponseDTO
                {
                    IdVenta = v.IdVenta,
                    Fecha = v.Fecha,
                    Total = v.Total,
                    IdCliente = v.IdCliente,
                    NombreCliente = v.IdClienteNavigation == null
                        ? null
                        : v.IdClienteNavigation.Nombre + " "
                            + v.IdClienteNavigation.Apellido
                })
                .FirstOrDefaultAsync();
        }

        public async Task<VentaResponseDTO?> Create(VentaCreateDTO dto)
        {
            if (dto.IdCliente.HasValue)
            {
                var cliente = await _context.Cliente
                    .FindAsync(dto.IdCliente.Value);

                if (cliente == null)
                    return null;
            }

            var venta = new Venta
            {
                Fecha = dto.Fecha,
                Total = dto.Total,
                IdCliente = dto.IdCliente
            };

            _context.Venta.Add(venta);
            await _context.SaveChangesAsync();

            return await GetById(venta.IdVenta);
        }

        public async Task<bool> Delete(int id)
        {
            var venta = await _context.Venta.FindAsync(id);

            if (venta == null)
                return false;

            _context.Venta.Remove(venta);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<VentaResponseDTO> Comprar(int idCliente)
        {
            await using var transaccion = await _context.Database
                .BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                var carrito = await _context.Carrito
                    .Include(c => c.Detallecarrito)
                        .ThenInclude(d => d.IdProductoNavigation)
                    .FirstOrDefaultAsync(c => c.IdCliente == idCliente);

                if (carrito == null)
                    throw new InvalidOperationException(
                        "No se encontró el carrito del cliente.");

                if (!carrito.Detallecarrito.Any())
                    throw new InvalidOperationException(
                        "El carrito está vacío.");

                foreach (var detalle in carrito.Detallecarrito)
                {
                    var producto = detalle.IdProductoNavigation;

                    if (detalle.Cantidad <= 0)
                        throw new InvalidOperationException(
                            $"La cantidad del producto {producto.Nombre} no es válida.");

                    if (producto.Stock < detalle.Cantidad)
                        throw new InvalidOperationException(
                            $"No hay stock suficiente de {producto.Nombre}. " +
                            $"Stock disponible: {producto.Stock}.");
                }

                var venta = new Venta
                {
                    Fecha = DateTime.Now,
                    IdCliente = idCliente,
                    Total = 0
                };

                foreach (var detalle in carrito.Detallecarrito)
                {
                    var producto = detalle.IdProductoNavigation;

                    decimal subtotal = producto.PrecioVenta * detalle.Cantidad;

                    var detalleVenta = new Detalleventa
                    {
                        IdProducto = producto.IdProducto,
                        Cantidad = detalle.Cantidad,
                        PrecioVenta = producto.PrecioVenta,
                        Subtotal = subtotal
                    };

                    venta.Detalleventa.Add(detalleVenta);

                    producto.Stock -= detalle.Cantidad;

                    venta.Total += subtotal;
                }

                _context.Venta.Add(venta);

                _context.Detallecarrito.RemoveRange(carrito.Detallecarrito);

                await _context.SaveChangesAsync();

                await transaccion.CommitAsync();

                return (await GetById(venta.IdVenta))!;
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }
        }
    }
}
