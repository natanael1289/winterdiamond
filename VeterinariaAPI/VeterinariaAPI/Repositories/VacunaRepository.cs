using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Vacuna;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Repositories
{
    public class VacunaRepository
    {
        private readonly VeterinariaContext _context;

        public VacunaRepository(VeterinariaContext context)
        {
            _context = context;
        }

        public async Task<List<VacunaResponseDTO>> GetAll()
        {
            return await _context.Vacuna
                .Select(v => new VacunaResponseDTO
                {
                    IdVacuna = v.IdVacuna,
                    Nombre = v.Nombre,
                    Descripcion = v.Descripcion,
                    DuracionMeses = v.DuracionMeses,
                    Precio = v.Precio
                })
                .ToListAsync();
        }

        public async Task<VacunaResponseDTO?> GetById(int id)
        {
            return await _context.Vacuna
                .Where(v => v.IdVacuna == id)
                .Select(v => new VacunaResponseDTO
                {
                    IdVacuna = v.IdVacuna,
                    Nombre = v.Nombre,
                    Descripcion = v.Descripcion,
                    DuracionMeses = v.DuracionMeses,
                    Precio = v.Precio
                })
                .FirstOrDefaultAsync();
        }

        public async Task<VacunaResponseDTO> Create(
            VacunaCreateDTO dto)
        {
            var vacuna = new Vacuna
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                DuracionMeses = dto.DuracionMeses,
                Precio = dto.Precio
            };

            _context.Vacuna.Add(vacuna);

            await _context.SaveChangesAsync();

            return new VacunaResponseDTO
            {
                IdVacuna = vacuna.IdVacuna,
                Nombre = vacuna.Nombre,
                Descripcion = vacuna.Descripcion,
                DuracionMeses = vacuna.DuracionMeses,
                Precio = vacuna.Precio
            };
        }

        public async Task<VacunaResponseDTO?> Update(
            int id,
            VacunaUpdateDTO dto)
        {
            var vacuna = await _context.Vacuna.FindAsync(id);

            if (vacuna == null)
                return null;

            vacuna.Nombre = dto.Nombre;
            vacuna.Descripcion = dto.Descripcion;
            vacuna.DuracionMeses = dto.DuracionMeses;
            vacuna.Precio = dto.Precio;

            await _context.SaveChangesAsync();

            return new VacunaResponseDTO
            {
                IdVacuna = vacuna.IdVacuna,
                Nombre = vacuna.Nombre,
                Descripcion = vacuna.Descripcion,
                DuracionMeses = vacuna.DuracionMeses,
                Precio = vacuna.Precio
            };
        }

        public async Task<bool> Delete(int id)
        {
            var vacuna = await _context.Vacuna.FindAsync(id);

            if (vacuna == null)
                return false;

            bool tieneVacunaciones = await _context.Vacunacion
                .AnyAsync(v => v.IdVacuna == id);

            if (tieneVacunaciones)
                return false;

            _context.Vacuna.Remove(vacuna);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}