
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

        // CREAR DETALLE
        public async Task<DetalleCompraResponseDTO?> Create(
            DetalleCompraCreateDTO dto)
        {
            if (dto.Cantidad <= 0 || dto.PrecioCompra < 0)
                return null;

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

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

            producto.Stock += dto.Cantidad;

            _context.Detallecompra.Add(detalle);

            await _context.SaveChangesAsync();

            await ActualizarTotalCompra(dto.IdCompra);

            await transaction.CommitAsync();

            return await GetById(detalle.IdDetalleCompra);
        }

        public async Task<DetalleCompraResponseDTO?> Update(
            int id, DetalleCompraUpdateDTO dto)
        {
            if (dto.Cantidad <= 0 || dto.PrecioCompra < 0)
                return null;

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            var detalle = await _context.Detallecompra
                .FindAsync(id);

            if (detalle == null)
                return null;

            var compra = await _context.Compra
                .FindAsync(dto.IdCompra);

            if (compra == null)
                return null;

            var productoAnterior = await _context.Producto
                .FindAsync(detalle.IdProducto);

            var productoNuevo = await _context.Producto
                .FindAsync(dto.IdProducto);

            if (productoAnterior == null || productoNuevo == null)
                return null;

            int compraAnterior = detalle.IdCompra;

            if (detalle.IdProducto == dto.IdProducto)
            {
                int stockNuevo =
                    productoAnterior.Stock - detalle.Cantidad + dto.Cantidad;

                if (stockNuevo < 0)
                    return null;

                productoAnterior.Stock = stockNuevo;
            }
            else
            {
                int stockAnterior =
                    productoAnterior.Stock - detalle.Cantidad;

                if (stockAnterior < 0)
                    return null;

                productoAnterior.Stock = stockAnterior;

                // Sumamos las unidades al nuevo producto.
                productoNuevo.Stock += dto.Cantidad;
            }

            detalle.IdCompra = dto.IdCompra;
            detalle.IdProducto = dto.IdProducto;
            detalle.Cantidad = dto.Cantidad;
            detalle.PrecioCompra = dto.PrecioCompra;
            detalle.Subtotal = dto.Cantidad * dto.PrecioCompra;

            await _context.SaveChangesAsync();

            await ActualizarTotalCompra(compraAnterior);

            if (compraAnterior != dto.IdCompra)
                await ActualizarTotalCompra(dto.IdCompra);

            await transaction.CommitAsync();

            return await GetById(id);
        }

        public async Task<bool> Delete(int id)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            var detalle = await _context.Detallecompra
                .FindAsync(id);

            if (detalle == null)
                return false;

            var producto = await _context.Producto
                .FindAsync(detalle.IdProducto);

            if (producto == null)
                return false;

            int idCompra = detalle.IdCompra;

            if (producto.Stock < detalle.Cantidad)
                return false;

            producto.Stock -= detalle.Cantidad;

            _context.Detallecompra.Remove(detalle);

            await _context.SaveChangesAsync();

            await ActualizarTotalCompra(idCompra);

            await transaction.CommitAsync();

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
