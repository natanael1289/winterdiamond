using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Proveedor;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Repositories
{
    public class ProveedorRepository
    {
        private readonly VeterinariaContext _context;

        public ProveedorRepository(VeterinariaContext context)
        {
            _context = context;
        }

        public async Task<List<ProveedorResponseDTO>> GetAll()
        {
            return await _context.Proveedor
                .Select(p => new ProveedorResponseDTO
                {
                    IdProveedor = p.IdProveedor,
                    Nombre = p.Nombre,
                    Telefono = p.Telefono,
                    Mail = p.Mail,
                    Direccion = p.Direccion
                })
                .ToListAsync();
        }

        public async Task<ProveedorResponseDTO?> GetById(int id)
        {
            return await _context.Proveedor
                .Where(p => p.IdProveedor == id)
                .Select(p => new ProveedorResponseDTO
                {
                    IdProveedor = p.IdProveedor,
                    Nombre = p.Nombre,
                    Telefono = p.Telefono,
                    Mail = p.Mail,
                    Direccion = p.Direccion
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ProveedorResponseDTO> Create(
            ProveedorCreateDTO dto)
        {
            var proveedor = new Proveedor
            {
                Nombre = dto.Nombre,
                Telefono = dto.Telefono,
                Mail = dto.Mail,
                Direccion = dto.Direccion
            };

            _context.Proveedor.Add(proveedor);

            await _context.SaveChangesAsync();

            return new ProveedorResponseDTO
            {
                IdProveedor = proveedor.IdProveedor,
                Nombre = proveedor.Nombre,
                Telefono = proveedor.Telefono,
                Mail = proveedor.Mail,
                Direccion = proveedor.Direccion
            };
        }

        public async Task<ProveedorResponseDTO?> Update(
            int id, ProveedorUpdateDTO dto)
        {
            var proveedor = await _context.Proveedor.FindAsync(id);

            if (proveedor == null)
                return null;

            proveedor.Nombre = dto.Nombre;
            proveedor.Telefono = dto.Telefono;
            proveedor.Mail = dto.Mail;
            proveedor.Direccion = dto.Direccion;

            await _context.SaveChangesAsync();

            return new ProveedorResponseDTO
            {
                IdProveedor = proveedor.IdProveedor,
                Nombre = proveedor.Nombre,
                Telefono = proveedor.Telefono,
                Mail = proveedor.Mail,
                Direccion = proveedor.Direccion
            };
        }

        public async Task<bool> Delete(int id)
        {
            var proveedor = await _context.Proveedor.FindAsync(id);

            if (proveedor == null)
                return false;

            _context.Proveedor.Remove(proveedor);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}