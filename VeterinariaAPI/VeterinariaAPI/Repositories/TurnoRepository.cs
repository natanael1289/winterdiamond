
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Turno;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Repositories
{
    public class TurnoRepository
    {
        private readonly VeterinariaContext _context;

        public TurnoRepository(VeterinariaContext context)
        {
            _context = context;
        }

        public async Task<List<TurnoResponseDTO>> GetAll()
        {
            return await _context.Turno
                .AsNoTracking()
                .Select(t => new TurnoResponseDTO
                {
                    IdTurno = t.IdTurno,
                    Fecha = t.Fecha,
                    Hora = t.Hora,
                    Estado = t.Estado,
                    TipoTurno = t.TipoTurno,
                    Motivo = t.Motivo,

                    IdMascota = t.IdMascota,
                    NombreMascota = t.IdMascotaNavigation.Nombre,

                    NombreCliente = t.IdMascotaNavigation.IdClienteNavigation.Nombre
                        + " " +
                        t.IdMascotaNavigation.IdClienteNavigation.Apellido,

                    IdServicio = t.IdServicio,
                    NombreServicio = t.IdServicioNavigation != null
                        ? t.IdServicioNavigation.Nombre
                        : null,

                    IdVeterinario = t.IdVeterinario,
                    NombreVeterinario = t.IdVeterinarioNavigation != null
                        ? t.IdVeterinarioNavigation.IdEmpleadoNavigation.Nombre
                        + " " +
                        t.IdVeterinarioNavigation.IdEmpleadoNavigation.Apellido
                        : null
                })
                .ToListAsync();
        }

        public async Task<TurnoResponseDTO?> GetById(int id)
        {
            return await _context.Turno
                .AsNoTracking()
                .Where(t => t.IdTurno == id)
                .Select(t => new TurnoResponseDTO
                {
                    IdTurno = t.IdTurno,
                    Fecha = t.Fecha,
                    Hora = t.Hora,
                    Estado = t.Estado,
                    TipoTurno = t.TipoTurno,
                    Motivo = t.Motivo,

                    IdMascota = t.IdMascota,
                    NombreMascota = t.IdMascotaNavigation.Nombre,

                    NombreCliente = t.IdMascotaNavigation.IdClienteNavigation.Nombre
                        + " " +
                        t.IdMascotaNavigation.IdClienteNavigation.Apellido,

                    IdServicio = t.IdServicio,
                    NombreServicio = t.IdServicioNavigation != null
                        ? t.IdServicioNavigation.Nombre
                        : null,

                    IdVeterinario = t.IdVeterinario,
                    NombreVeterinario = t.IdVeterinarioNavigation != null
                        ? t.IdVeterinarioNavigation.IdEmpleadoNavigation.Nombre
                        : null
                })
                .FirstOrDefaultAsync();
        }

        public async Task<TurnoResponseDTO?> Create(TurnoCreateDTO dto)
        {
            var valido = await ValidarDatos(
                dto.Fecha,
                dto.Hora,
                dto.Estado,
                dto.TipoTurno,
                dto.IdMascota,
                dto.IdServicio,
                dto.IdVeterinario,
                null);

            if (!valido)
                return null;

            var turno = new Turno
            {
                Fecha = dto.Fecha,
                Hora = dto.Hora,
                Estado = dto.Estado,
                TipoTurno = dto.TipoTurno,
                Motivo = dto.Motivo,
                IdMascota = dto.IdMascota,
                IdServicio = dto.IdServicio,
                IdVeterinario = dto.IdVeterinario
            };

            _context.Turno.Add(turno);
            await _context.SaveChangesAsync();

            return await GetById(turno.IdTurno);
        }

        public async Task<TurnoResponseDTO?> Update(
            int id,
            TurnoUpdateDTO dto)
        {
            var turno = await _context.Turno.FindAsync(id);

            if (turno == null)
                return null;

            var valido = await ValidarDatos(
                dto.Fecha,
                dto.Hora,
                dto.Estado,
                dto.TipoTurno,
                dto.IdMascota,
                dto.IdServicio,
                dto.IdVeterinario,
                id);

            if (!valido)
                return null;

            turno.Fecha = dto.Fecha;
            turno.Hora = dto.Hora;
            turno.Estado = dto.Estado;
            turno.TipoTurno = dto.TipoTurno;
            turno.Motivo = dto.Motivo;
            turno.IdMascota = dto.IdMascota;
            turno.IdServicio = dto.IdServicio;
            turno.IdVeterinario = dto.IdVeterinario;

            await _context.SaveChangesAsync();

            return await GetById(id);
        }

        public async Task<TurnoResponseDTO?> Confirmar(int id)
        {
            var turno = await _context.Turno.FindAsync(id);

            if (turno == null)
                return null;

            // Un turno ya cerrado no puede volver a confirmarse.
            if (turno.Estado == "Realizado" || turno.Estado == "Cancelado")
                return null;

            if (turno.Estado != "Confirmado")
            {
                turno.Estado = "Confirmado";
                await _context.SaveChangesAsync();
            }

            return await GetById(id);
        }

        public async Task<bool> Delete(int id)
        {
            var turno = await _context.Turno.FindAsync(id);

            if (turno == null)
                return false;

            var tieneConsultas = await _context.Consulta
                .AnyAsync(c => c.IdTurno == id);

            if (tieneConsultas)
                return false;

            _context.Turno.Remove(turno);
            await _context.SaveChangesAsync();

            return true;
        }

        private async Task<bool> ValidarDatos(
            DateTime fecha,
            TimeSpan hora,
            string estado,
            string tipoTurno,
            int idMascota,
            int? idServicio,
            int? idVeterinario,
            int? idTurnoActual)
        {
            if (tipoTurno != "Consulta" && tipoTurno != "Servicio")
                return false;

            var mascotaExiste = await _context.Mascota
                .AnyAsync(m => m.IdMascota == idMascota);

            if (!mascotaExiste)
                return false;

            if (tipoTurno == "Consulta")
            {
                if (!idVeterinario.HasValue || idServicio.HasValue)
                    return false;
            }

            if (tipoTurno == "Servicio" && !idServicio.HasValue)
                return false;

            if (idServicio.HasValue)
            {
                var servicioExiste = await _context.Servicio
                    .AnyAsync(s => s.IdServicio == idServicio.Value);

                if (!servicioExiste)
                    return false;
            }

            if (idVeterinario.HasValue)
            {
                var veterinarioExiste = await _context.Veterinario
                    .AnyAsync(v => v.IdEmpleado == idVeterinario.Value);

                if (!veterinarioExiste)
                    return false;
            }

            if (estado != "Cancelado")
            {
                var turnoMascotaExistente = await _context.Turno
                    .AnyAsync(t =>
                        t.IdTurno != idTurnoActual &&
                        t.IdMascota == idMascota &&
                        t.Fecha == fecha &&
                        t.Hora == hora &&
                        t.Estado != "Cancelado");

                if (turnoMascotaExistente)
                    return false;

                if (idVeterinario.HasValue)
                {
                    var turnoVeterinarioExistente = await _context.Turno
                        .AnyAsync(t =>
                            t.IdTurno != idTurnoActual &&
                            t.IdVeterinario == idVeterinario.Value &&
                            t.Fecha == fecha &&
                            t.Hora == hora &&
                            t.Estado != "Cancelado");

                    if (turnoVeterinarioExistente)
                        return false;
                }
            }

            return true;
        }
    }
}
