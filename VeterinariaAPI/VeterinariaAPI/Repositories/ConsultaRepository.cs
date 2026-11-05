using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Consulta;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Repositories
{
    public class ConsultaRepository
    {
        private readonly VeterinariaContext _context;

        public ConsultaRepository(VeterinariaContext context)
        {
            _context = context;
        }

        public async Task<List<ConsultaResponseDTO>> GetAll()
        {
            return await _context.Consulta
                .Select(c => new ConsultaResponseDTO
                {
                    IdConsulta = c.IdConsulta,
                    Fecha = c.Fecha,
                    Motivo = c.Motivo,
                    Diagnostico = c.Diagnostico,
                    Tratamiento = c.Tratamiento,
                    Observaciones = c.Observaciones,
                    Precio = c.Precio,
                    IdMascota = c.IdMascota,
                    IdVeterinario = c.IdVeterinario,
                    IdTipoConsulta = c.IdTipoConsulta,
                    IdTurno = c.IdTurno
                })
                .ToListAsync();
        }

        public async Task<ConsultaResponseDTO?> GetById(int id)
        {
            return await _context.Consulta
                .Where(c => c.IdConsulta == id)
                .Select(c => new ConsultaResponseDTO
                {
                    IdConsulta = c.IdConsulta,
                    Fecha = c.Fecha,
                    Motivo = c.Motivo,
                    Diagnostico = c.Diagnostico,
                    Tratamiento = c.Tratamiento,
                    Observaciones = c.Observaciones,
                    Precio = c.Precio,
                    IdMascota = c.IdMascota,
                    IdVeterinario = c.IdVeterinario,
                    IdTipoConsulta = c.IdTipoConsulta,
                    IdTurno = c.IdTurno
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ConsultaResponseDTO?> Create(
            ConsultaCreateDTO dto)
        {
            var mascota = await _context.Mascota
                .FindAsync(dto.IdMascota);

            if (mascota == null)
                return null;

            var veterinario = await _context.Veterinario
                .FindAsync(dto.IdVeterinario);

            if (veterinario == null)
                return null;

            var tipoConsulta = await _context.Tipoconsulta
                .FindAsync(dto.IdTipoConsulta);

            if (tipoConsulta == null)
                return null;

            if (dto.IdTurno.HasValue)
            {
                var turno = await _context.Turno
                    .FindAsync(dto.IdTurno.Value);

                if (turno == null)
                    return null;
            }

            var consulta = new Consulta
            {
                Fecha = dto.Fecha,
                Motivo = dto.Motivo,
                Diagnostico = dto.Diagnostico,
                Tratamiento = dto.Tratamiento,
                Observaciones = dto.Observaciones,
                Precio = dto.Precio,
                IdMascota = dto.IdMascota,
                IdVeterinario = dto.IdVeterinario,
                IdTipoConsulta = dto.IdTipoConsulta,
                IdTurno = dto.IdTurno
            };

            _context.Consulta.Add(consulta);

            await _context.SaveChangesAsync();

            return new ConsultaResponseDTO
            {
                IdConsulta = consulta.IdConsulta,
                Fecha = consulta.Fecha,
                Motivo = consulta.Motivo,
                Diagnostico = consulta.Diagnostico,
                Tratamiento = consulta.Tratamiento,
                Observaciones = consulta.Observaciones,
                Precio = consulta.Precio,
                IdMascota = consulta.IdMascota,
                IdVeterinario = consulta.IdVeterinario,
                IdTipoConsulta = consulta.IdTipoConsulta,
                IdTurno = consulta.IdTurno
            };
        }

        public async Task<ConsultaResponseDTO?> Update(
            int id,
            ConsultaUpdateDTO dto)
        {
            var consulta = await _context.Consulta
                .FindAsync(id);

            if (consulta == null)
                return null;

            var mascota = await _context.Mascota
                .FindAsync(dto.IdMascota);

            if (mascota == null)
                return null;

            var veterinario = await _context.Veterinario
                .FindAsync(dto.IdVeterinario);

            if (veterinario == null)
                return null;

            var tipoConsulta = await _context.Tipoconsulta
                .FindAsync(dto.IdTipoConsulta);

            if (tipoConsulta == null)
                return null;

            if (dto.IdTurno.HasValue)
            {
                var turno = await _context.Turno
                    .FindAsync(dto.IdTurno.Value);

                if (turno == null)
                    return null;
            }

            consulta.Fecha = dto.Fecha;
            consulta.Motivo = dto.Motivo;
            consulta.Diagnostico = dto.Diagnostico;
            consulta.Tratamiento = dto.Tratamiento;
            consulta.Observaciones = dto.Observaciones;
            consulta.Precio = dto.Precio;
            consulta.IdMascota = dto.IdMascota;
            consulta.IdVeterinario = dto.IdVeterinario;
            consulta.IdTipoConsulta = dto.IdTipoConsulta;
            consulta.IdTurno = dto.IdTurno;

            await _context.SaveChangesAsync();

            return new ConsultaResponseDTO
            {
                IdConsulta = consulta.IdConsulta,
                Fecha = consulta.Fecha,
                Motivo = consulta.Motivo,
                Diagnostico = consulta.Diagnostico,
                Tratamiento = consulta.Tratamiento,
                Observaciones = consulta.Observaciones,
                Precio = consulta.Precio,
                IdMascota = consulta.IdMascota,
                IdVeterinario = consulta.IdVeterinario,
                IdTipoConsulta = consulta.IdTipoConsulta,
                IdTurno = consulta.IdTurno
            };
        }

        public async Task<bool> Delete(int id)
        {
            var consulta = await _context.Consulta
                .FindAsync(id);

            if (consulta == null)
                return false;

            _context.Consulta.Remove(consulta);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}