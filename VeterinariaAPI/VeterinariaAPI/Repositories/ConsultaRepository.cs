using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Consulta;
using VeterinariaAPI.Models;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Repositories
{
    public class ConsultaRepository : IConsultaRepository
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

        public async Task<PaginaResultadoDTO<ConsultaResponseDTO>> BuscarAsync(
            string? nombre,
            int? idTipoConsulta,
            DateTime? fecha,
            int? idVeterinario,
            int? idMascota,
            int pagina,
            int tamano)
        {
            IQueryable<Consulta> query = _context.Consulta.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(nombre))
            {
                var texto = nombre.Trim();

                query = query.Where(c =>
                    c.IdMascotaNavigation.Nombre.Contains(texto) ||
                    (c.IdMascotaNavigation.IdClienteNavigation.Nombre + " " +
                        c.IdMascotaNavigation.IdClienteNavigation.Apellido)
                        .Contains(texto) ||
                    (c.IdVeterinarioNavigation.IdEmpleadoNavigation.Nombre + " " +
                        c.IdVeterinarioNavigation.IdEmpleadoNavigation.Apellido)
                        .Contains(texto));
            }

            if (idTipoConsulta.HasValue)
            {
                query = query.Where(c =>
                    c.IdTipoConsulta == idTipoConsulta.Value);
            }

            if (fecha.HasValue)
            {
                var desde = fecha.Value.Date;
                var hasta = desde.AddDays(1);

                query = query.Where(c => c.Fecha >= desde && c.Fecha < hasta);
            }

            if (idVeterinario.HasValue)
            {
                query = query.Where(c =>
                    c.IdVeterinario == idVeterinario.Value);
            }

            if (idMascota.HasValue)
            {
                query = query.Where(c => c.IdMascota == idMascota.Value);
            }

            return await Paginacion.PaginarAsync(
                query
                    .OrderByDescending(c => c.Fecha)
                    .ThenByDescending(c => c.IdConsulta)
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
                    }),
                pagina,
                tamano);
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

                if (turnoAsociado.TipoTurno != "Consulta")
                    return null;

                if (turnoAsociado.Estado != "Pendiente" &&
                    turnoAsociado.Estado != "Confirmado")
                    return null;

                if (turnoAsociado.IdMascota != dto.IdMascota)
                    return null;

                if (turnoAsociado.IdVeterinario != dto.IdVeterinario)
                    return null;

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

            Turno? turnoAnterior = null;

            if (consulta.IdTurno.HasValue)
            {
                turnoAnterior = await _context.Turno
                    .FindAsync(consulta.IdTurno.Value);
            }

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

                bool esElMismoTurno =
                    consulta.IdTurno == dto.IdTurno;

                if (!esElMismoTurno &&
                    turnoNuevo.Estado != "Pendiente" &&
                    turnoNuevo.Estado != "Confirmado")
                    return null;

                bool yaTieneOtraConsulta = await _context.Consulta
                    .AnyAsync(c =>
                        c.IdTurno == dto.IdTurno.Value &&
                        c.IdConsulta != id);

                if (yaTieneOtraConsulta)
                    return null;
            }

            if (turnoAnterior != null &&
                consulta.IdTurno != dto.IdTurno &&
                turnoAnterior.Estado == "Realizado")
            {
                turnoAnterior.Estado = "Pendiente";
            }

            if (turnoNuevo != null)
            {
                turnoNuevo.Estado = "Realizado";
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
