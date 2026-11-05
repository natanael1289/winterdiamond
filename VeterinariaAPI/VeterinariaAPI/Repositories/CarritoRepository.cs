using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Carrito;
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
                    FechaCreacion = c.FechaCreacion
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
                    FechaCreacion = c.FechaCreacion
                })
                .FirstOrDefaultAsync();
        }

        public async Task<CarritoResponseDTO?> Create(
            CarritoCreateDTO dto)
        {
            var cliente = await _context.Cliente
                .FindAsync(dto.IdCliente);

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

            return new CarritoResponseDTO
            {
                IdCarrito = carrito.IdCarrito,
                IdCliente = carrito.IdCliente,
                NombreCliente = cliente.Nombre + " " + cliente.Apellido,
                FechaCreacion = carrito.FechaCreacion
            };
        }

        public async Task<CarritoResponseDTO?> Update(
            int id, CarritoUpdateDTO dto)
        {
            var carrito = await _context.Carrito.FindAsync(id);

            if (carrito == null)
                return null;

            var cliente = await _context.Cliente
                .FindAsync(dto.IdCliente);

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

            return new CarritoResponseDTO
            {
                IdCarrito = carrito.IdCarrito,
                IdCliente = carrito.IdCliente,
                NombreCliente = cliente.Nombre + " " + cliente.Apellido,
                FechaCreacion = carrito.FechaCreacion
            };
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