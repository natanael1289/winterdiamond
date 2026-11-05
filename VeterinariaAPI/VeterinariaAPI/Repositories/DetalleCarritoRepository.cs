using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.DetalleCarrito;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Repositories
{
    public class DetalleCarritoRepository
    {
        private readonly VeterinariaContext _context;

        public DetalleCarritoRepository(VeterinariaContext context)
        {
            _context = context;
        }

        public async Task<List<DetalleCarritoResponseDTO>> GetAll()
        {
            return await _context.Detallecarrito
                .Select(d => new DetalleCarritoResponseDTO
                {
                    IdDetalleCarrito = d.IdDetalleCarrito,
                    IdCarrito = d.IdCarrito,
                    IdProducto = d.IdProducto,
                    NombreProducto = d.IdProductoNavigation.Nombre,
                    Cantidad = d.Cantidad
                })
                .ToListAsync();
        }

        public async Task<DetalleCarritoResponseDTO?> GetById(int id)
        {
            return await _context.Detallecarrito
                .Where(d => d.IdDetalleCarrito == id)
                .Select(d => new DetalleCarritoResponseDTO
                {
                    IdDetalleCarrito = d.IdDetalleCarrito,
                    IdCarrito = d.IdCarrito,
                    IdProducto = d.IdProducto,
                    NombreProducto = d.IdProductoNavigation.Nombre,
                    Cantidad = d.Cantidad
                })
                .FirstOrDefaultAsync();
        }

        public async Task<DetalleCarritoResponseDTO?> Create(
            DetalleCarritoCreateDTO dto)
        {
            var carrito = await _context.Carrito
                .FindAsync(dto.IdCarrito);

            if (carrito == null)
                return null;

            var producto = await _context.Producto
                .FindAsync(dto.IdProducto);

            if (producto == null)
                return null;

            bool existe = await _context.Detallecarrito.AnyAsync(d =>
                d.IdCarrito == dto.IdCarrito &&
                d.IdProducto == dto.IdProducto);

            if (existe)
                return null;

            var detalle = new Detallecarrito
            {
                IdCarrito = dto.IdCarrito,
                IdProducto = dto.IdProducto,
                Cantidad = dto.Cantidad
            };

            _context.Detallecarrito.Add(detalle);
            await _context.SaveChangesAsync();

            return new DetalleCarritoResponseDTO
            {
                IdDetalleCarrito = detalle.IdDetalleCarrito,
                IdCarrito = detalle.IdCarrito,
                IdProducto = detalle.IdProducto,
                NombreProducto = producto.Nombre,
                Cantidad = detalle.Cantidad
            };
        }

        public async Task<DetalleCarritoResponseDTO?> Update(
            int id, DetalleCarritoUpdateDTO dto)
        {
            var detalle = await _context.Detallecarrito
                .FindAsync(id);

            if (detalle == null)
                return null;

            var carrito = await _context.Carrito
                .FindAsync(dto.IdCarrito);

            if (carrito == null)
                return null;

            var producto = await _context.Producto
                .FindAsync(dto.IdProducto);

            if (producto == null)
                return null;

            bool duplicado = await _context.Detallecarrito.AnyAsync(d =>
                d.IdDetalleCarrito != id &&
                d.IdCarrito == dto.IdCarrito &&
                d.IdProducto == dto.IdProducto);

            if (duplicado)
                return null;

            detalle.IdCarrito = dto.IdCarrito;
            detalle.IdProducto = dto.IdProducto;
            detalle.Cantidad = dto.Cantidad;

            await _context.SaveChangesAsync();

            return new DetalleCarritoResponseDTO
            {
                IdDetalleCarrito = detalle.IdDetalleCarrito,
                IdCarrito = detalle.IdCarrito,
                IdProducto = detalle.IdProducto,
                NombreProducto = producto.Nombre,
                Cantidad = detalle.Cantidad
            };
        }

        public async Task<bool> Delete(int id)
        {
            var detalle = await _context.Detallecarrito
                .FindAsync(id);

            if (detalle == null)
                return false;

            _context.Detallecarrito.Remove(detalle);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}