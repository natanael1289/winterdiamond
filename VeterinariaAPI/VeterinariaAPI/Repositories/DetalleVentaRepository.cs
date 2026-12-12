using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.DetalleVenta;
using VeterinariaAPI.Models;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Repositories
{
    public class DetalleVentaRepository : IDetalleVentaRepository
    {
        private readonly VeterinariaContext _context;

        public DetalleVentaRepository(VeterinariaContext context)
        {
            _context = context;
        }

        public async Task<List<DetalleVentaResponseDTO>> GetAll()
        {
            return await _context.Detalleventa
                .Select(d => new DetalleVentaResponseDTO
                {
                    IdDetalleVenta = d.IdDetalleVenta,
                    IdVenta = d.IdVenta,
                    IdProducto = d.IdProducto,
                    NombreProducto = d.IdProductoNavigation.Nombre,
                    Cantidad = d.Cantidad,
                    PrecioVenta = d.PrecioVenta,
                    Subtotal = d.Subtotal
                })
                .ToListAsync();
        }

        public async Task<DetalleVentaResponseDTO?> GetById(int id)
        {
            return await _context.Detalleventa
                .Where(d => d.IdDetalleVenta == id)
                .Select(d => new DetalleVentaResponseDTO
                {
                    IdDetalleVenta = d.IdDetalleVenta,
                    IdVenta = d.IdVenta,
                    IdProducto = d.IdProducto,
                    NombreProducto = d.IdProductoNavigation.Nombre,
                    Cantidad = d.Cantidad,
                    PrecioVenta = d.PrecioVenta,
                    Subtotal = d.Subtotal
                })
                .FirstOrDefaultAsync();
        }

        public async Task<DetalleVentaResponseDTO?> Create(
            DetalleVentaCreateDTO dto)
        {
            var venta = await _context.Venta.FindAsync(dto.IdVenta);

            if (venta == null)
                return null;

            var producto = await _context.Producto.FindAsync(dto.IdProducto);

            if (producto == null)
                return null;

            var detalle = new Detalleventa
            {
                IdVenta = dto.IdVenta,
                IdProducto = dto.IdProducto,
                Cantidad = dto.Cantidad,
                PrecioVenta = dto.PrecioVenta,
                Subtotal = dto.Cantidad * dto.PrecioVenta
            };

            _context.Detalleventa.Add(detalle);
            await _context.SaveChangesAsync();

            await ActualizarTotalVenta(dto.IdVenta);

            return await GetById(detalle.IdDetalleVenta);
        }

        public async Task<DetalleVentaResponseDTO?> Update(
            int id, DetalleVentaUpdateDTO dto)
        {
            var detalle = await _context.Detalleventa.FindAsync(id);

            if (detalle == null)
                return null;

            var venta = await _context.Venta.FindAsync(dto.IdVenta);

            if (venta == null)
                return null;

            var producto = await _context.Producto.FindAsync(dto.IdProducto);

            if (producto == null)
                return null;

            int ventaAnterior = detalle.IdVenta;

            detalle.IdVenta = dto.IdVenta;
            detalle.IdProducto = dto.IdProducto;
            detalle.Cantidad = dto.Cantidad;
            detalle.PrecioVenta = dto.PrecioVenta;
            detalle.Subtotal = dto.Cantidad * dto.PrecioVenta;

            await _context.SaveChangesAsync();

            await ActualizarTotalVenta(ventaAnterior);

            if (ventaAnterior != dto.IdVenta)
                await ActualizarTotalVenta(dto.IdVenta);

            return await GetById(id);
        }

        public async Task<bool> Delete(int id)
        {
            var detalle = await _context.Detalleventa.FindAsync(id);

            if (detalle == null)
                return false;

            int idVenta = detalle.IdVenta;

            _context.Detalleventa.Remove(detalle);
            await _context.SaveChangesAsync();

            await ActualizarTotalVenta(idVenta);

            return true;
        }

        private async Task ActualizarTotalVenta(int idVenta)
        {
            var venta = await _context.Venta.FindAsync(idVenta);

            if (venta == null)
                return;

            venta.Total = await _context.Detalleventa
                .Where(d => d.IdVenta == idVenta)
                .SumAsync(d => (decimal?)d.Subtotal) ?? 0;

            await _context.SaveChangesAsync();
        }
    }
}
