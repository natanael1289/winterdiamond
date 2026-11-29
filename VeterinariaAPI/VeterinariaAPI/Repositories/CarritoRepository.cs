using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Carrito;
using VeterinariaAPI.DTOs.DetalleCarrito;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Repositories
{
    public class CarritoRepository
    {
        private readonly VeterinariaContext _context;

        public CarritoRepository(VeterinariaContext context)
        {
            _context = context;
        }

        public async Task<List<CarritoResponseDTO>> GetAll(string? orden = null)
        {
            var query = _context.Carrito
                .Select(c => new CarritoResponseDTO
                {
                    IdCarrito = c.IdCarrito,
                    IdCliente = c.IdCliente,
                    NombreCliente = c.IdClienteNavigation.Nombre + " "
                        + c.IdClienteNavigation.Apellido,
                    FechaCreacion = c.FechaCreacion,

                    Detalles = c.Detallecarrito.Select(d =>
                        new DetalleCarritoResponseDTO
                        {
                            IdDetalleCarrito = d.IdDetalleCarrito,
                            IdCarrito = d.IdCarrito,
                            IdProducto = d.IdProducto,
                            NombreProducto = d.IdProductoNavigation.Nombre,
                            ImageUrl = d.IdProductoNavigation.ImageUrl,
                            PrecioVenta = d.IdProductoNavigation.PrecioVenta,
                            Cantidad = d.Cantidad,
                            Subtotal = d.IdProductoNavigation.PrecioVenta * d.Cantidad
                        }).ToList(),

                    Total = c.Detallecarrito.Sum(d =>
                        (decimal?)(d.IdProductoNavigation.PrecioVenta * d.Cantidad)) ?? 0m
                });

            if (string.Equals(orden, "az", StringComparison.OrdinalIgnoreCase))
                query = query.OrderBy(c => c.NombreCliente);

            return await query.ToListAsync();
        }

        public async Task<CarritoResponseDTO?> GetById(int id)
        {
            return await _context.Carrito
                .Where(c => c.IdCarrito == id)
                .Select(c => new CarritoResponseDTO
                {
                    IdCarrito = c.IdCarrito,
                    IdCliente = c.IdCliente,
                    NombreCliente = c.IdClienteNavigation.Nombre + " "
                        + c.IdClienteNavigation.Apellido,
                    FechaCreacion = c.FechaCreacion,

                    Detalles = c.Detallecarrito.Select(d =>
                        new DetalleCarritoResponseDTO
                        {
                            IdDetalleCarrito = d.IdDetalleCarrito,
                            IdCarrito = d.IdCarrito,
                            IdProducto = d.IdProducto,
                            NombreProducto = d.IdProductoNavigation.Nombre,
                            ImageUrl = d.IdProductoNavigation.ImageUrl,
                            PrecioVenta = d.IdProductoNavigation.PrecioVenta,
                            Cantidad = d.Cantidad,
                            Subtotal = d.IdProductoNavigation.PrecioVenta * d.Cantidad
                        }).ToList(),

                    Total = c.Detallecarrito.Sum(d =>
                        (decimal?)(d.IdProductoNavigation.PrecioVenta * d.Cantidad)) ?? 0m
                })
                .FirstOrDefaultAsync();
        }

        // Busca el carrito correspondiente a un cliente.
        public async Task<CarritoResponseDTO?> GetByCliente(int idCliente)
        {
            return await _context.Carrito
                .Where(c => c.IdCliente == idCliente)
                .Select(c => new CarritoResponseDTO
                {
                    IdCarrito = c.IdCarrito,
                    IdCliente = c.IdCliente,
                    NombreCliente = c.IdClienteNavigation.Nombre + " "
                        + c.IdClienteNavigation.Apellido,
                    FechaCreacion = c.FechaCreacion,

                    Detalles = c.Detallecarrito.Select(d =>
                        new DetalleCarritoResponseDTO
                        {
                            IdDetalleCarrito = d.IdDetalleCarrito,
                            IdCarrito = d.IdCarrito,
                            IdProducto = d.IdProducto,
                            NombreProducto = d.IdProductoNavigation.Nombre,
                            ImageUrl = d.IdProductoNavigation.ImageUrl,
                            PrecioVenta = d.IdProductoNavigation.PrecioVenta,
                            Cantidad = d.Cantidad,
                            Subtotal = d.IdProductoNavigation.PrecioVenta * d.Cantidad
                        }).ToList(),

                    Total = c.Detallecarrito.Sum(d =>
                        (decimal?)(d.IdProductoNavigation.PrecioVenta * d.Cantidad)) ?? 0m
                })
                .FirstOrDefaultAsync();
        }

        // Obtiene el carrito del cliente o lo crea si todavía no existe.
        public async Task<CarritoResponseDTO?> GetOrCreateByCliente(int idCliente)
        {
            var carritoExistente = await GetByCliente(idCliente);

            if (carritoExistente != null)
                return carritoExistente;

            var clienteExiste = await _context.Cliente
                .AnyAsync(c => c.IdCliente == idCliente);

            if (!clienteExiste)
                return null;

            var carrito = new Carrito
            {
                IdCliente = idCliente,
                FechaCreacion = DateTime.UtcNow
            };

            _context.Carrito.Add(carrito);

            await _context.SaveChangesAsync();

            return await GetByCliente(idCliente);
        }

        // CRUD administrativo existente.
        public async Task<CarritoResponseDTO?> Create(CarritoCreateDTO dto)
        {
            var cliente = await _context.Cliente.FindAsync(dto.IdCliente);

            if (cliente == null)
                return null;

            var yaTieneCarrito = await _context.Carrito
                .AnyAsync(c => c.IdCliente == dto.IdCliente);

            if (yaTieneCarrito)
                return null;

            var carrito = new Carrito
            {
                IdCliente = dto.IdCliente,
                FechaCreacion = dto.FechaCreacion
            };

            _context.Carrito.Add(carrito);
            await _context.SaveChangesAsync();

            return await GetById(carrito.IdCarrito);
        }

        public async Task<CarritoResponseDTO?> Update(
            int id, CarritoUpdateDTO dto)
        {
            var carrito = await _context.Carrito.FindAsync(id);

            if (carrito == null)
                return null;

            var cliente = await _context.Cliente.FindAsync(dto.IdCliente);

            if (cliente == null)
                return null;

            var yaTieneOtroCarrito = await _context.Carrito
                .AnyAsync(c =>
                    c.IdCliente == dto.IdCliente &&
                    c.IdCarrito != id);

            if (yaTieneOtroCarrito)
                return null;

            carrito.IdCliente = dto.IdCliente;
            carrito.FechaCreacion = dto.FechaCreacion;

            await _context.SaveChangesAsync();

            return await GetById(id);
        }

        public async Task<bool> Delete(int id)
        {
            var carrito = await _context.Carrito.FindAsync(id);

            if (carrito == null)
                return false;

            _context.Carrito.Remove(carrito);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}