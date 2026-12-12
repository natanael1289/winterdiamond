
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Vacunacion;
using VeterinariaAPI.Models;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Repositories
{
    public class VacunacionRepository : IVacunacionRepository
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
                    NombreMascota = v.IdMascotaNavigation.Nombre,
                    EspecieMascota = v.IdMascotaNavigation.Especie,

                    IdVacuna = v.IdVacuna,
                    NombreVacuna = v.IdVacunaNavigation.Nombre
                })
                .ToListAsync();
        }

        public async Task<PaginaResultadoDTO<VacunacionResponseDTO>> BuscarAsync(
            string? nombre,
            int? idMascota,
            int? idVacuna,
            DateTime? fechaDesde,
            DateTime? fechaHasta,
            int pagina,
            int tamano)
        {
            IQueryable<Vacunacion> query = _context.Vacunacion.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(nombre))
            {
                var texto = nombre.Trim();

                query = query.Where(v =>
                    v.IdMascotaNavigation.Nombre.Contains(texto) ||
                    v.IdVacunaNavigation.Nombre.Contains(texto));
            }

            if (idMascota.HasValue)
            {
                query = query.Where(v => v.IdMascota == idMascota.Value);
            }

            if (idVacuna.HasValue)
            {
                query = query.Where(v => v.IdVacuna == idVacuna.Value);
            }

            if (fechaDesde.HasValue)
            {
                var desde = fechaDesde.Value.Date;

                query = query.Where(v => v.Fecha >= desde);
            }

            if (fechaHasta.HasValue)
            {
                var hasta = fechaHasta.Value.Date.AddDays(1);

                query = query.Where(v => v.Fecha < hasta);
            }

            return await Paginacion.PaginarAsync(
                query
                    .OrderByDescending(v => v.Fecha)
                    .ThenByDescending(v => v.IdVacunacion)
                    .Select(v => new VacunacionResponseDTO
                    {
                        IdVacunacion = v.IdVacunacion,
                        Fecha = v.Fecha,
                        ProximaFecha = v.ProximaFecha,
                        Precio = v.Precio,
                        Observaciones = v.Observaciones,
                        IdMascota = v.IdMascota,
                        NombreMascota = v.IdMascotaNavigation.Nombre,
                        EspecieMascota = v.IdMascotaNavigation.Especie,
                        IdVacuna = v.IdVacuna,
                        NombreVacuna = v.IdVacunaNavigation.Nombre
                    }),
                pagina,
                tamano);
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
                    NombreMascota = v.IdMascotaNavigation.Nombre,
                    EspecieMascota = v.IdMascotaNavigation.Especie,

                    IdVacuna = v.IdVacuna,
                    NombreVacuna = v.IdVacunaNavigation.Nombre
                })
                .FirstOrDefaultAsync();
        }

        public async Task<VacunacionResponseDTO?> Create(
            VacunacionCreateDTO dto)
        {
            var mascota = await _context.Mascota.FindAsync(dto.IdMascota);

            if (mascota == null)
                return null;

            var vacuna = await _context.Vacuna.FindAsync(dto.IdVacuna);

            if (vacuna == null)
                return null;

            var vacunacion = new Vacunacion
            {
                Fecha = dto.Fecha,
                ProximaFecha = dto.ProximaFecha,
                Precio = dto.Precio,
                Observaciones = dto.Observaciones,
                IdMascota = dto.IdMascota,
                IdVacuna = dto.IdVacuna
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
                NombreMascota = mascota.Nombre,
                EspecieMascota = mascota.Especie,

                IdVacuna = vacunacion.IdVacuna,
                NombreVacuna = vacuna.Nombre
            };
        }

        public async Task<VacunacionResponseDTO?> Update(
            int id,
            VacunacionUpdateDTO dto)
        {
            var vacunacion = await _context.Vacunacion.FindAsync(id);

            if (vacunacion == null)
                return null;

            var mascota = await _context.Mascota.FindAsync(dto.IdMascota);

            if (mascota == null)
                return null;

            var vacuna = await _context.Vacuna.FindAsync(dto.IdVacuna);

            if (vacuna == null)
                return null;

            vacunacion.Fecha = dto.Fecha;
            vacunacion.ProximaFecha = dto.ProximaFecha;
            vacunacion.Precio = dto.Precio;
            vacunacion.Observaciones = dto.Observaciones;
            vacunacion.IdMascota = dto.IdMascota;
            vacunacion.IdVacuna = dto.IdVacuna;

            await _context.SaveChangesAsync();

            return new VacunacionResponseDTO
            {
                IdVacunacion = vacunacion.IdVacunacion,
                Fecha = vacunacion.Fecha,
                ProximaFecha = vacunacion.ProximaFecha,
                Precio = vacunacion.Precio,
                Observaciones = vacunacion.Observaciones,

                IdMascota = vacunacion.IdMascota,
                NombreMascota = mascota.Nombre,
                EspecieMascota = mascota.Especie,

                IdVacuna = vacunacion.IdVacuna,
                NombreVacuna = vacuna.Nombre
            };
        }

        public async Task<bool> Delete(int id)
        {
            var vacunacion = await _context.Vacunacion.FindAsync(id);

            if (vacunacion == null)
                return false;

            _context.Vacunacion.Remove(vacunacion);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
