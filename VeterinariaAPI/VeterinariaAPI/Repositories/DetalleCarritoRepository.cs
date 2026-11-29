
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
                    ImageUrl = d.IdProductoNavigation.ImageUrl,
                    PrecioVenta = d.IdProductoNavigation.PrecioVenta,
                    Cantidad = d.Cantidad,
                    Subtotal = d.IdProductoNavigation.PrecioVenta * d.Cantidad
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
                    ImageUrl = d.IdProductoNavigation.ImageUrl,
                    PrecioVenta = d.IdProductoNavigation.PrecioVenta,
                    Cantidad = d.Cantidad,
                    Subtotal = d.IdProductoNavigation.PrecioVenta * d.Cantidad
                })
                .FirstOrDefaultAsync();
        }

        public async Task<DetalleCarritoResponseDTO?> Create(
            DetalleCarritoCreateDTO dto)
        {
            if (dto.Cantidad <= 0)
                return null;

            var carrito = await _context.Carrito
                .FindAsync(dto.IdCarrito);

            if (carrito == null)
                return null;

            var producto = await _context.Producto
                .FindAsync(dto.IdProducto);

            if (producto == null || producto.Stock < dto.Cantidad)
                return null;

            var detalle = await _context.Detallecarrito
                .FirstOrDefaultAsync(d =>
                    d.IdCarrito == dto.IdCarrito &&
                    d.IdProducto == dto.IdProducto);

            if (detalle != null)
            {
                int nuevaCantidad = detalle.Cantidad + dto.Cantidad;

                if (nuevaCantidad > producto.Stock)
                    return null;

                detalle.Cantidad = nuevaCantidad;
            }
            else
            {
                detalle = new Detallecarrito
                {
                    IdCarrito = dto.IdCarrito,
                    IdProducto = dto.IdProducto,
                    Cantidad = dto.Cantidad
                };

                _context.Detallecarrito.Add(detalle);
            }

            await _context.SaveChangesAsync();

            return new DetalleCarritoResponseDTO
            {
                IdDetalleCarrito = detalle.IdDetalleCarrito,
                IdCarrito = detalle.IdCarrito,
                IdProducto = detalle.IdProducto,
                NombreProducto = producto.Nombre,
                ImageUrl = producto.ImageUrl,
                PrecioVenta = producto.PrecioVenta,
                Cantidad = detalle.Cantidad,
                Subtotal = producto.PrecioVenta * detalle.Cantidad
            };
        }

        public async Task<DetalleCarritoResponseDTO?> Update(
            int id, DetalleCarritoUpdateDTO dto)
        {
            if (dto.Cantidad <= 0)
                return null;

            var detalle = await _context.Detallecarrito
                .FindAsync(id);

            if (detalle == null)
                return null;

            // No permitimos trasladar el detalle a otro carrito
            if (detalle.IdCarrito != dto.IdCarrito ||
                detalle.IdProducto != dto.IdProducto)
                return null;

            var producto = await _context.Producto
                .FindAsync(detalle.IdProducto);

            if (producto == null || dto.Cantidad > producto.Stock)
                return null;

            detalle.Cantidad = dto.Cantidad;

            await _context.SaveChangesAsync();

            return new DetalleCarritoResponseDTO
            {
                IdDetalleCarrito = detalle.IdDetalleCarrito,
                IdCarrito = detalle.IdCarrito,
                IdProducto = detalle.IdProducto,
                NombreProducto = producto.Nombre,
                ImageUrl = producto.ImageUrl,
                PrecioVenta = producto.PrecioVenta,
                Cantidad = detalle.Cantidad,
                Subtotal = producto.PrecioVenta * detalle.Cantidad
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

        // Agregar o sumar un producto al carrito de un cliente.
        // El IdCarrito se obtiene previamente desde el token del cliente.
        public async Task<DetalleCarritoResponseDTO?> AgregarProductoCliente(
            int idCarrito, DetalleCarritoClienteCreateDTO dto)
        {
            var detalleCreate = new DetalleCarritoCreateDTO
            {
                IdCarrito = idCarrito,
                IdProducto = dto.IdProducto,
                Cantidad = dto.Cantidad
            };

            return await Create(detalleCreate);
        }

        // Actualizar la cantidad de un producto,
        // verificando que el carrito pertenezca al cliente.
        public async Task<DetalleCarritoResponseDTO?> ActualizarCantidadCliente(
            int idCliente, int idProducto, int cantidad)
        {
            if (cantidad <= 0)
                return null;

            var detalle = await _context.Detallecarrito
                .Include(d => d.IdCarritoNavigation)
                .Include(d => d.IdProductoNavigation)
                .FirstOrDefaultAsync(d =>
                    d.IdProducto == idProducto &&
                    d.IdCarritoNavigation.IdCliente == idCliente);

            if (detalle == null)
                return null;

            var producto = detalle.IdProductoNavigation;

            if (cantidad > producto.Stock)
                return null;

            detalle.Cantidad = cantidad;

            await _context.SaveChangesAsync();

            return new DetalleCarritoResponseDTO
            {
                IdDetalleCarrito = detalle.IdDetalleCarrito,
                IdCarrito = detalle.IdCarrito,
                IdProducto = detalle.IdProducto,
                NombreProducto = producto.Nombre,
                ImageUrl = producto.ImageUrl,
                PrecioVenta = producto.PrecioVenta,
                Cantidad = detalle.Cantidad,
                Subtotal = producto.PrecioVenta * detalle.Cantidad
            };
        }

        // Eliminar un producto del carrito del cliente autenticado.
        public async Task<bool> EliminarProductoCliente(
            int idCliente, int idProducto)
        {
            var detalle = await _context.Detallecarrito
                .Include(d => d.IdCarritoNavigation)
                .FirstOrDefaultAsync(d =>
                    d.IdProducto == idProducto &&
                    d.IdCarritoNavigation.IdCliente == idCliente);

            if (detalle == null)
                return false;

            _context.Detallecarrito.Remove(detalle);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
