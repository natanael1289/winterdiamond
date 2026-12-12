using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Mascota;
using VeterinariaAPI.Models;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Repositories
{
    public class MascotaRepository : IMascotaRepository
    {
        private readonly VeterinariaContext _context;

        public MascotaRepository(VeterinariaContext context)
        {
            _context = context;
        }

        public async Task<List<MascotaResponseDTO>> GetAll()
        {
            return await _context.Mascota
                .Select(m => new MascotaResponseDTO
                {
                    IdMascota = m.IdMascota,
                    Nombre = m.Nombre,
                    Especie = m.Especie,
                    Raza = m.Raza,
                    Sexo = m.Sexo,
                    FechaNacimiento = m.FechaNacimiento,
                    Peso = m.Peso,
                    Observaciones = m.Observaciones,
                    IdCliente = m.IdCliente,

                     NombreCliente = m.IdClienteNavigation.Nombre + " " +
                            m.IdClienteNavigation.Apellido,
                    ImageUrl = m.ImageUrl,
                    ImageKey = m.ImageKey
                })
                .ToListAsync();
        }
        public async Task<PaginaResultadoDTO<MascotaResponseDTO>> BuscarAsync(
            string? nombre,
            string? especie,
            string? raza,
            int? idCliente,
            int pagina,
            int tamano)
        {
            IQueryable<Mascota> query = _context.Mascota.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(nombre))
            {
                var texto = nombre.Trim();

                query = query.Where(m => m.Nombre.Contains(texto));
            }

            if (!string.IsNullOrWhiteSpace(especie))
            {
                var texto = especie.Trim();

                query = query.Where(m => m.Especie.Contains(texto));
            }

            if (!string.IsNullOrWhiteSpace(raza))
            {
                var texto = raza.Trim();

                query = query.Where(m =>
                    m.Raza != null && m.Raza.Contains(texto));
            }

            if (idCliente.HasValue)
            {
                query = query.Where(m => m.IdCliente == idCliente.Value);
            }

            return await Paginacion.PaginarAsync(
                query
                    .OrderBy(m => m.Nombre)
                    .ThenBy(m => m.IdMascota)
                    .Select(m => new MascotaResponseDTO
                    {
                        IdMascota = m.IdMascota,
                        Nombre = m.Nombre,
                        Especie = m.Especie,
                        Raza = m.Raza,
                        Sexo = m.Sexo,
                        FechaNacimiento = m.FechaNacimiento,
                        Peso = m.Peso,
                        Observaciones = m.Observaciones,
                        IdCliente = m.IdCliente,
                        NombreCliente = m.IdClienteNavigation.Nombre + " " +
                            m.IdClienteNavigation.Apellido,
                        ImageUrl = m.ImageUrl,
                        ImageKey = m.ImageKey
                    }),
                pagina,
                tamano);
        }

        public async Task<List<MascotaResponseDTO>> GetByCliente(int idCliente)
        {
            return await _context.Mascota
                .Where(m => m.IdCliente == idCliente)
                .Select(m => new MascotaResponseDTO
                {
                    IdMascota = m.IdMascota,
                    Nombre = m.Nombre,
                    Especie = m.Especie,
                    Raza = m.Raza,
                    Sexo = m.Sexo,
                    FechaNacimiento = m.FechaNacimiento,
                    Peso = m.Peso,
                    Observaciones = m.Observaciones,
                    IdCliente = m.IdCliente,
                    NombreCliente = m.IdClienteNavigation.Nombre + " " +
                m.IdClienteNavigation.Apellido,
                    ImageUrl = m.ImageUrl,
                    ImageKey = m.ImageKey
                })
                .ToListAsync();
        }

        public async Task<MascotaResponseDTO?> GetById(int id)
        {
            return await _context.Mascota
                .Where(m => m.IdMascota == id)
                .Select(m => new MascotaResponseDTO
                {
                    IdMascota = m.IdMascota,
                    Nombre = m.Nombre,
                    Especie = m.Especie,
                    Raza = m.Raza,
                    Sexo = m.Sexo,
                    FechaNacimiento = m.FechaNacimiento,
                    Peso = m.Peso,
                    Observaciones = m.Observaciones,
                    IdCliente = m.IdCliente,
                    NombreCliente = m.IdClienteNavigation.Nombre + " " +
                m.IdClienteNavigation.Apellido,
                    ImageUrl = m.ImageUrl,
                    ImageKey = m.ImageKey
                })
                .FirstOrDefaultAsync();
        }

        public async Task<MascotaResponseDTO> Create(MascotaCreateDTO dto)
        {
            var mascota = new Mascota
            {
                Nombre = dto.Nombre,
                Especie = dto.Especie,
                Raza = dto.Raza,
                Sexo = dto.Sexo,
                FechaNacimiento = dto.FechaNacimiento,
                Peso = dto.Peso,
                Observaciones = dto.Observaciones,
                IdCliente = dto.IdCliente
            };

            _context.Mascota.Add(mascota);
            await _context.SaveChangesAsync();

            return new MascotaResponseDTO
            {
                IdMascota = mascota.IdMascota,
                Nombre = mascota.Nombre,
                Especie = mascota.Especie,
                Raza = mascota.Raza,
                Sexo = mascota.Sexo,
                FechaNacimiento = mascota.FechaNacimiento,
                Peso = mascota.Peso,
                Observaciones = mascota.Observaciones,
                IdCliente = mascota.IdCliente,
                ImageUrl = mascota.ImageUrl,
                ImageKey = mascota.ImageKey
            };
        }

        public async Task<MascotaResponseDTO?> Update(int id, MascotaUpdateDTO dto)
        {
            var mascota = await _context.Mascota.FindAsync(id);

            if (mascota == null)
                return null;

            mascota.Nombre = dto.Nombre;
            mascota.Especie = dto.Especie;
            mascota.Raza = dto.Raza;
            mascota.Sexo = dto.Sexo;
            mascota.FechaNacimiento = dto.FechaNacimiento;
            mascota.Peso = dto.Peso;
            mascota.Observaciones = dto.Observaciones;
            mascota.IdCliente = dto.IdCliente;

            await _context.SaveChangesAsync();

            return new MascotaResponseDTO
            {
                IdMascota = mascota.IdMascota,
                Nombre = mascota.Nombre,
                Especie = mascota.Especie,
                Raza = mascota.Raza,
                Sexo = mascota.Sexo,
                FechaNacimiento = mascota.FechaNacimiento,
                Peso = mascota.Peso,
                Observaciones = mascota.Observaciones,
                IdCliente = mascota.IdCliente,
                ImageUrl = mascota.ImageUrl,
                ImageKey = mascota.ImageKey
            };
        }

        public async Task<bool> UpdateImage(
    int id,
    string imageUrl,
    string imageKey)
        {
            var mascota = await _context.Mascota.FindAsync(id);

            if (mascota == null)
                return false;

            mascota.ImageUrl = imageUrl;
            mascota.ImageKey = imageKey;

            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<bool> Delete(int id)
        {
            var mascota = await _context.Mascota.FindAsync(id);

            if (mascota == null)
                return false;

            _context.Mascota.Remove(mascota);
            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<bool> UpdateMyPet(
    int id,
    int idCliente,
    MascotaClienteCreateDTO dto)
        {
            await using var transaccion = await _context.Database
                .BeginTransactionAsync(
                    System.Data.IsolationLevel.Serializable);

            var mascota = await _context.Mascota
                .AsTracking()
                .FirstOrDefaultAsync(m =>
                    m.IdMascota == id &&
                    m.IdCliente == idCliente);

            if (mascota == null)
                return false;

            mascota.Nombre = dto.Nombre;
            mascota.Especie = dto.Especie;
            mascota.Raza = dto.Raza;
            mascota.Sexo = dto.Sexo;
            mascota.FechaNacimiento = dto.FechaNacimiento;
            mascota.Peso = dto.Peso;
            mascota.Observaciones = dto.Observaciones;

            await _context.SaveChangesAsync();
            await transaccion.CommitAsync();

            return true;
        }
    }

}
