using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Compra;
using VeterinariaAPI.Models;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Repositories
{
    public class CompraRepository : ICompraRepository
    {
        private readonly VeterinariaContext _context;

        public CompraRepository(VeterinariaContext context)
        {
            _context = context;
        }

        public async Task<List<CompraResponseDTO>> GetAll()
        {
            return await _context.Compra
                .Select(c => new CompraResponseDTO
                {
                    IdCompra = c.IdCompra,
                    Fecha = c.Fecha,
                    Total = c.Total,
                    IdProveedor = c.IdProveedor,
                    NombreProveedor = c.IdProveedorNavigation.Nombre                    
                })
                .ToListAsync();
        }

        public async Task<PaginaResultadoDTO<CompraResponseDTO>> BuscarAsync(
            string? proveedor,
            DateTime? fechaDesde,
            DateTime? fechaHasta,
            int pagina,
            int tamano)
        {
            IQueryable<Compra> query = _context.Compra.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(proveedor))
            {
                var texto = proveedor.Trim();

                query = query.Where(c =>
                    c.IdProveedorNavigation.Nombre.Contains(texto));
            }

            if (fechaDesde.HasValue)
            {
                var desde = fechaDesde.Value.Date;

                query = query.Where(c => c.Fecha >= desde);
            }

            if (fechaHasta.HasValue)
            {
                var hasta = fechaHasta.Value.Date.AddDays(1);

                query = query.Where(c => c.Fecha < hasta);
            }

            return await Paginacion.PaginarAsync(
                query
                    .OrderByDescending(c => c.Fecha)
                    .ThenByDescending(c => c.IdCompra)
                    .Select(c => new CompraResponseDTO
                    {
                        IdCompra = c.IdCompra,
                        Fecha = c.Fecha,
                        Total = c.Total,
                        IdProveedor = c.IdProveedor,
                        NombreProveedor = c.IdProveedorNavigation.Nombre
                    }),
                pagina,
                tamano);
        }

        public async Task<CompraResponseDTO?> GetById(int id)
        {
            return await _context.Compra
                .Where(c => c.IdCompra == id)
                .Select(c => new CompraResponseDTO
                {
                    IdCompra = c.IdCompra,
                    Fecha = c.Fecha,
                    Total = c.Total,
                    IdProveedor = c.IdProveedor,
                    NombreProveedor = c.IdProveedorNavigation.Nombre
                })
                .FirstOrDefaultAsync();
        }

        public async Task<CompraResponseDTO?> Create(
            CompraCreateDTO dto)
        {
            var proveedor = await _context.Proveedor
                .FindAsync(dto.IdProveedor);

            if (proveedor == null)
                return null;            

            var compra = new Compra
            {
                Fecha = dto.Fecha,
                Total = dto.Total,
                IdProveedor = dto.IdProveedor
            };

            _context.Compra.Add(compra);
            await _context.SaveChangesAsync();

            return await GetById(compra.IdCompra);
        }

        public async Task<CompraResponseDTO?> CreateReposicion(
            CompraReposicionCreateDTO dto)
        {
            if (dto.Items == null || dto.Items.Count == 0)
                return null;

            var proveedor = await _context.Proveedor
                .FindAsync(dto.IdProveedor);

            if (proveedor == null)
                return null;

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            var compra = new Compra
            {
                Fecha = dto.Fecha,
                Total = 0,
                IdProveedor = dto.IdProveedor
            };

            _context.Compra.Add(compra);
            await _context.SaveChangesAsync();

            decimal total = 0;

            foreach (var item in dto.Items)
            {
                if (item.Cantidad <= 0 || item.PrecioCompra <= 0)
                {
                    await transaction.RollbackAsync();
                    return null;
                }

                var producto = await _context.Producto
                    .FindAsync(item.IdProducto);

                if (producto == null)
                {
                    await transaction.RollbackAsync();
                    return null;
                }

                var detalle = new Detallecompra
                {
                    IdCompra = compra.IdCompra,
                    IdProducto = item.IdProducto,
                    Cantidad = item.Cantidad,
                    PrecioCompra = item.PrecioCompra,
                    Subtotal = item.Cantidad * item.PrecioCompra
                };

                producto.Stock += item.Cantidad;

                _context.Detallecompra.Add(detalle);

                total += detalle.Subtotal;
            }

            compra.Total = total;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return await GetById(compra.IdCompra);
        }
        
        public async Task<CompraResponseDTO?> Update(int id, CompraUpdateDTO dto)
        {
            var compra = await _context.Compra.FindAsync(id);

            if (compra == null)
                return null;
            
            if (compra.IdProveedor != dto.IdProveedor)
            {
                bool tieneDetalles = await _context.Detallecompra
                    .AnyAsync(d => d.IdCompra == id);

                if (tieneDetalles)
                    return null;
            }

            var proveedor = await _context.Proveedor
                .FindAsync(dto.IdProveedor);

            if (proveedor == null)
                return null;

            compra.Fecha = dto.Fecha;
            compra.Total = dto.Total;
            compra.IdProveedor = dto.IdProveedor;

            await _context.SaveChangesAsync();

            return await GetById(id);
        }


        public async Task<bool> Delete(int id)
        {
            var compra = await _context.Compra.FindAsync(id);

            if (compra == null)
                return false;

            _context.Compra.Remove(compra);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
