using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.TipoConsulta;
using VeterinariaAPI.Models;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Repositories
{
    public class TipoConsultaRepository : ITipoConsultaRepository
    {
        private readonly VeterinariaContext _context;

        public TipoConsultaRepository(VeterinariaContext context)
        {
            _context = context;
        }

        public async Task<List<TipoConsultaResponseDTO>> GetAll()
        {
            return await _context.Tipoconsulta
                .Select(t => new TipoConsultaResponseDTO
                {
                    IdTipoConsulta = t.IdTipoConsulta,
                    Nombre = t.Nombre,
                    Descripcion = t.Descripcion,
                    Precio = t.Precio
                })
                .ToListAsync();
        }

        public async Task<TipoConsultaResponseDTO?> GetById(int id)
        {
            return await _context.Tipoconsulta
                .Where(t => t.IdTipoConsulta == id)
                .Select(t => new TipoConsultaResponseDTO
                {
                    IdTipoConsulta = t.IdTipoConsulta,
                    Nombre = t.Nombre,
                    Descripcion = t.Descripcion,
                    Precio = t.Precio
                })
                .FirstOrDefaultAsync();
        }

        public async Task<TipoConsultaResponseDTO> Create(
            TipoConsultaCreateDTO dto)
        {
            var tipoConsulta = new Tipoconsulta
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Precio = dto.Precio
            };

            _context.Tipoconsulta.Add(tipoConsulta);

            await _context.SaveChangesAsync();

            return new TipoConsultaResponseDTO
            {
                IdTipoConsulta = tipoConsulta.IdTipoConsulta,
                Nombre = tipoConsulta.Nombre,
                Descripcion = tipoConsulta.Descripcion,
                Precio = tipoConsulta.Precio
            };
        }

        public async Task<TipoConsultaResponseDTO?> Update(
            int id,
            TipoConsultaUpdateDTO dto)
        {
            var tipoConsulta = await _context.Tipoconsulta
                .FindAsync(id);

            if (tipoConsulta == null)
                return null;

            tipoConsulta.Nombre = dto.Nombre;
            tipoConsulta.Descripcion = dto.Descripcion;
            tipoConsulta.Precio = dto.Precio;

            await _context.SaveChangesAsync();

            return new TipoConsultaResponseDTO
            {
                IdTipoConsulta = tipoConsulta.IdTipoConsulta,
                Nombre = tipoConsulta.Nombre,
                Descripcion = tipoConsulta.Descripcion,
                Precio = tipoConsulta.Precio
            };
        }

        public async Task<bool> Delete(int id)
        {
            var tipoConsulta = await _context.Tipoconsulta
                .FindAsync(id);

            if (tipoConsulta == null)
                return false;

            _context.Tipoconsulta.Remove(tipoConsulta);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
