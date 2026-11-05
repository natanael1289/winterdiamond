using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Venta;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Repositories
{
    public class VentaRepository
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
                            + v.IdClienteNavigation.Apellido,
                    IdEmpleado = v.IdEmpleado,
                    NombreEmpleado = v.IdEmpleadoNavigation.Nombre
                        + " " + v.IdEmpleadoNavigation.Apellido
                })
                .ToListAsync();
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
                            + v.IdClienteNavigation.Apellido,
                    IdEmpleado = v.IdEmpleado,
                    NombreEmpleado = v.IdEmpleadoNavigation.Nombre
                        + " " + v.IdEmpleadoNavigation.Apellido
                })
                .FirstOrDefaultAsync();
        }

        public async Task<VentaResponseDTO?> Create(VentaCreateDTO dto)
        {
            var empleado = await _context.Empleado
                .FindAsync(dto.IdEmpleado);

            if (empleado == null)
                return null;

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
                IdCliente = dto.IdCliente,
                IdEmpleado = dto.IdEmpleado
            };

            _context.Venta.Add(venta);
            await _context.SaveChangesAsync();

            return await GetById(venta.IdVenta);
        }

        public async Task<VentaResponseDTO?> Update(
            int id, VentaUpdateDTO dto)
        {
            var venta = await _context.Venta.FindAsync(id);

            if (venta == null)
                return null;

            var empleado = await _context.Empleado
                .FindAsync(dto.IdEmpleado);

            if (empleado == null)
                return null;

            if (dto.IdCliente.HasValue)
            {
                var cliente = await _context.Cliente
                    .FindAsync(dto.IdCliente.Value);

                if (cliente == null)
                    return null;
            }

            venta.Fecha = dto.Fecha;
            venta.Total = dto.Total;
            venta.IdCliente = dto.IdCliente;
            venta.IdEmpleado = dto.IdEmpleado;

            await _context.SaveChangesAsync();

            return await GetById(id);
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
    }
}