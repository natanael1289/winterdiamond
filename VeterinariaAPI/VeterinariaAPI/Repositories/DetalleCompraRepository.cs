using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.DetalleCompra;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Repositories
{
    public class DetalleCompraRepository
    {
        private readonly VeterinariaContext _context;

        public DetalleCompraRepository(VeterinariaContext context)
        {
            _context = context;
        }

        public async Task<List<DetalleCompraResponseDTO>> GetAll()
        {
            return await _context.Detallecompra
                .Select(d => new DetalleCompraResponseDTO
                {
                    IdDetalleCompra = d.IdDetalleCompra,
                    IdCompra = d.IdCompra,
                    IdProducto = d.IdProducto,
                    NombreProducto = d.IdProductoNavigation.Nombre,
                    Cantidad = d.Cantidad,
                    PrecioCompra = d.PrecioCompra,
                    Subtotal = d.Subtotal
                })
                .ToListAsync();
        }

        public async Task<DetalleCompraResponseDTO?> GetById(int id)
        {
            return await _context.Detallecompra
                .Where(d => d.IdDetalleCompra == id)
                .Select(d => new DetalleCompraResponseDTO
                {
                    IdDetalleCompra = d.IdDetalleCompra,
                    IdCompra = d.IdCompra,
                    IdProducto = d.IdProducto,
                    NombreProducto = d.IdProductoNavigation.Nombre,
                    Cantidad = d.Cantidad,
                    PrecioCompra = d.PrecioCompra,
                    Subtotal = d.Subtotal
                })
                .FirstOrDefaultAsync();
        }

        public async Task<DetalleCompraResponseDTO?> Create(
            DetalleCompraCreateDTO dto)
        {
            var compra = await _context.Compra
                .FindAsync(dto.IdCompra);

            if (compra == null)
                return null;

            var producto = await _context.Producto
                .FindAsync(dto.IdProducto);

            if (producto == null)
                return null;

            var detalle = new Detallecompra
            {
                IdCompra = dto.IdCompra,
                IdProducto = dto.IdProducto,
                Cantidad = dto.Cantidad,
                PrecioCompra = dto.PrecioCompra,
                Subtotal = dto.Cantidad * dto.PrecioCompra
            };

            _context.Detallecompra.Add(detalle);
            await _context.SaveChangesAsync();

            await ActualizarTotalCompra(dto.IdCompra);

            return await GetById(detalle.IdDetalleCompra);
        }

        public async Task<DetalleCompraResponseDTO?> Update(
            int id, DetalleCompraUpdateDTO dto)
        {
            var detalle = await _context.Detallecompra
                .FindAsync(id);

            if (detalle == null)
                return null;

            var compra = await _context.Compra
                .FindAsync(dto.IdCompra);

            if (compra == null)
                return null;

            var producto = await _context.Producto
                .FindAsync(dto.IdProducto);

            if (producto == null)
                return null;

            int compraAnterior = detalle.IdCompra;

            detalle.IdCompra = dto.IdCompra;
            detalle.IdProducto = dto.IdProducto;
            detalle.Cantidad = dto.Cantidad;
            detalle.PrecioCompra = dto.PrecioCompra;
            detalle.Subtotal = dto.Cantidad * dto.PrecioCompra;

            await _context.SaveChangesAsync();

            await ActualizarTotalCompra(compraAnterior);

            if (compraAnterior != dto.IdCompra)
                await ActualizarTotalCompra(dto.IdCompra);

            return await GetById(id);
        }

        public async Task<bool> Delete(int id)
        {
            var detalle = await _context.Detallecompra
                .FindAsync(id);

            if (detalle == null)
                return false;

            int idCompra = detalle.IdCompra;

            _context.Detallecompra.Remove(detalle);
            await _context.SaveChangesAsync();

            await ActualizarTotalCompra(idCompra);

            return true;
        }

        private async Task ActualizarTotalCompra(int idCompra)
        {
            var compra = await _context.Compra
                .FindAsync(idCompra);

            if (compra == null)
                return;

            compra.Total = await _context.Detallecompra
                .Where(d => d.IdCompra == idCompra)
                .SumAsync(d => (decimal?)d.Subtotal) ?? 0;

            await _context.SaveChangesAsync();
        }
    }
}