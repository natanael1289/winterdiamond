using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Compra;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Repositories
{
    public class CompraRepository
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