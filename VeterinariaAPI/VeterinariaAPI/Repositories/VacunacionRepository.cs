using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Vacunacion;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Repositories
{
    public class VacunacionRepository
    {
        private readonly VeterinariaContext _context;

        public VacunacionRepository(VeterinariaContext context)
        {
            _context = context;
        }

        public async Task<List<VacunacionResponseDTO>> GetAll()
        {
            return await _context.Vacunacion
                .Select(v => new VacunacionResponseDTO
                {
                    IdVacunacion = v.IdVacunacion,
                    Fecha = v.Fecha,
                    ProximaFecha = v.ProximaFecha,
                    Precio = v.Precio,
                    Observaciones = v.Observaciones,
                    IdMascota = v.IdMascota,
                    IdVacuna = v.IdVacuna,
                    IdVeterinario = v.IdVeterinario
                })
                .ToListAsync();
        }

        public async Task<VacunacionResponseDTO?> GetById(int id)
        {
            return await _context.Vacunacion
                .Where(v => v.IdVacunacion == id)
                .Select(v => new VacunacionResponseDTO
                {
                    IdVacunacion = v.IdVacunacion,
                    Fecha = v.Fecha,
                    ProximaFecha = v.ProximaFecha,
                    Precio = v.Precio,
                    Observaciones = v.Observaciones,
                    IdMascota = v.IdMascota,
                    IdVacuna = v.IdVacuna,
                    IdVeterinario = v.IdVeterinario
                })
                .FirstOrDefaultAsync();
        }

        public async Task<VacunacionResponseDTO?> Create(
            VacunacionCreateDTO dto)
        {
            var mascota = await _context.Mascota
                .FindAsync(dto.IdMascota);

            if (mascota == null)
                return null;

            var vacuna = await _context.Vacuna
                .FindAsync(dto.IdVacuna);

            if (vacuna == null)
                return null;

            var veterinario = await _context.Veterinario
                .FindAsync(dto.IdVeterinario);

            if (veterinario == null)
                return null;

            var vacunacion = new Vacunacion
            {
                Fecha = dto.Fecha,
                ProximaFecha = dto.ProximaFecha,
                Precio = dto.Precio,
                Observaciones = dto.Observaciones,
                IdMascota = dto.IdMascota,
                IdVacuna = dto.IdVacuna,
                IdVeterinario = dto.IdVeterinario
            };

            _context.Vacunacion.Add(vacunacion);

            await _context.SaveChangesAsync();

            return new VacunacionResponseDTO
            {
                IdVacunacion = vacunacion.IdVacunacion,
                Fecha = vacunacion.Fecha,
                ProximaFecha = vacunacion.ProximaFecha,
                Precio = vacunacion.Precio,
                Observaciones = vacunacion.Observaciones,
                IdMascota = vacunacion.IdMascota,
                IdVacuna = vacunacion.IdVacuna,
                IdVeterinario = vacunacion.IdVeterinario
            };
        }

        public async Task<VacunacionResponseDTO?> Update(
            int id,
            VacunacionUpdateDTO dto)
        {
            var vacunacion = await _context.Vacunacion
                .FindAsync(id);

            if (vacunacion == null)
                return null;

            var mascota = await _context.Mascota
                .FindAsync(dto.IdMascota);

            if (mascota == null)
                return null;

            var vacuna = await _context.Vacuna
                .FindAsync(dto.IdVacuna);

            if (vacuna == null)
                return null;

            var veterinario = await _context.Veterinario
                .FindAsync(dto.IdVeterinario);

            if (veterinario == null)
                return null;

            vacunacion.Fecha = dto.Fecha;
            vacunacion.ProximaFecha = dto.ProximaFecha;
            vacunacion.Precio = dto.Precio;
            vacunacion.Observaciones = dto.Observaciones;
            vacunacion.IdMascota = dto.IdMascota;
            vacunacion.IdVacuna = dto.IdVacuna;
            vacunacion.IdVeterinario = dto.IdVeterinario;

            await _context.SaveChangesAsync();

            return new VacunacionResponseDTO
            {
                IdVacunacion = vacunacion.IdVacunacion,
                Fecha = vacunacion.Fecha,
                ProximaFecha = vacunacion.ProximaFecha,
                Precio = vacunacion.Precio,
                Observaciones = vacunacion.Observaciones,
                IdMascota = vacunacion.IdMascota,
                IdVacuna = vacunacion.IdVacuna,
                IdVeterinario = vacunacion.IdVeterinario
            };
        }

        public async Task<bool> Delete(int id)
        {
            var vacunacion = await _context.Vacunacion
                .FindAsync(id);

            if (vacunacion == null)
                return false;

            _context.Vacunacion.Remove(vacunacion);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}