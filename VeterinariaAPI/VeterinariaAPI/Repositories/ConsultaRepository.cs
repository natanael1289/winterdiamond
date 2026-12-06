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


        public async Task<List<ConsultaResponseDTO>> GetByCliente(int idCliente)
        {
            return await _context.Consulta
                .Where(c => c.IdMascotaNavigation.IdCliente == idCliente)
                .OrderByDescending(c => c.Fecha)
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

            Turno? turnoAsociado = null;

            if (dto.IdTurno.HasValue)
            {
                turnoAsociado = await _context.Turno
                    .FindAsync(dto.IdTurno.Value);

                if (turnoAsociado == null)
                    return null;

                // El turno debe ser de tipo Consulta.
                if (turnoAsociado.TipoTurno != "Consulta")
                    return null;

                // Solamente se permiten turnos pendientes o confirmados.
                if (turnoAsociado.Estado != "Pendiente" &&
                    turnoAsociado.Estado != "Confirmado")
                    return null;

                // La mascota debe coincidir con la del turno.
                if (turnoAsociado.IdMascota != dto.IdMascota)
                    return null;

                // El veterinario debe coincidir con el del turno.
                if (turnoAsociado.IdVeterinario != dto.IdVeterinario)
                    return null;

                // Evitar que un turno tenga más de una consulta.
                var yaTieneConsulta = await _context.Consulta
                    .AnyAsync(c => c.IdTurno == dto.IdTurno.Value);

                if (yaTieneConsulta)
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

            // Si tiene un turno asociado, marcarlo como realizado.
            if (turnoAsociado != null)
            {
                turnoAsociado.Estado = "Realizado";
            }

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

            // Guardamos el turno que tenía asociado anteriormente.
            Turno? turnoAnterior = null;

            if (consulta.IdTurno.HasValue)
            {
                turnoAnterior = await _context.Turno
                    .FindAsync(consulta.IdTurno.Value);
            }

            // Buscamos y validamos el nuevo turno, si corresponde.
            Turno? turnoNuevo = null;

            if (dto.IdTurno.HasValue)
            {
                turnoNuevo = await _context.Turno
                    .FindAsync(dto.IdTurno.Value);

                if (turnoNuevo == null)
                    return null;

                if (turnoNuevo.TipoTurno != "Consulta")
                    return null;

                if (turnoNuevo.IdMascota != dto.IdMascota)
                    return null;

                if (turnoNuevo.IdVeterinario != dto.IdVeterinario)
                    return null;

                // Si es el mismo turno que ya tenía esta consulta,
                // permitimos que continúe en estado Realizado.
                bool esElMismoTurno =
                    consulta.IdTurno == dto.IdTurno;

                if (!esElMismoTurno &&
                    turnoNuevo.Estado != "Pendiente" &&
                    turnoNuevo.Estado != "Confirmado")
                    return null;

                // Comprobamos que no esté asociado a otra consulta.
                bool yaTieneOtraConsulta = await _context.Consulta
                    .AnyAsync(c =>
                        c.IdTurno == dto.IdTurno.Value &&
                        c.IdConsulta != id);

                if (yaTieneOtraConsulta)
                    return null;
            }

            // Si cambiamos o quitamos el turno anterior,
            // lo dejamos nuevamente pendiente.
            if (turnoAnterior != null &&
                consulta.IdTurno != dto.IdTurno &&
                turnoAnterior.Estado == "Realizado")
            {
                turnoAnterior.Estado = "Pendiente";
            }

            // Si hay un nuevo turno asociado, lo marcamos como realizado.
            if (turnoNuevo != null)
            {
                turnoNuevo.Estado = "Realizado";
            }

            // Actualizamos los datos de la consulta.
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

            if (consulta.IdTurno.HasValue)
            {
                var turno = await _context.Turno
                    .FindAsync(consulta.IdTurno.Value);

                if (turno != null && turno.Estado == "Realizado")
                {
                    turno.Estado = "Pendiente";
                }
            }

            _context.Consulta.Remove(consulta);

            await _context.SaveChangesAsync();

            return true;
        }

    }
}