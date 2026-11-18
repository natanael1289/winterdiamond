using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Empleado;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Repositories
{
    public class EmpleadoRepository
    {
        private readonly VeterinariaContext _context;

        public EmpleadoRepository(VeterinariaContext context)
        {
            _context = context;
        }

        public async Task<List<EmpleadoResponseDTO>> GetAll()
        {
            return await _context.Empleado
                .Select(e => new EmpleadoResponseDTO
                {
                    IdEmpleado = e.IdEmpleado,
                    Nombre = e.Nombre,
                    Apellido = e.Apellido,
                    Documento = e.Documento,
                    Telefono = e.Telefono,
                    Mail = e.Mail,
                    Cargo = e.Cargo
                })
                .ToListAsync();
        }

        public async Task<EmpleadoResponseDTO?> GetById(int id)
        {
            return await _context.Empleado
                .Where(e => e.IdEmpleado == id)
                .Select(e => new EmpleadoResponseDTO
                {
                    IdEmpleado = e.IdEmpleado,
                    Nombre = e.Nombre,
                    Apellido = e.Apellido,
                    Documento = e.Documento,
                    Telefono = e.Telefono,
                    Mail = e.Mail,
                    Cargo = e.Cargo
                })
                .FirstOrDefaultAsync();
        }

        public async Task<EmpleadoResponseDTO> Create(EmpleadoCreateDTO dto)
        {
            var empleado = new Empleado
            {
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                Documento = dto.Documento,
                Telefono = dto.Telefono,
                Mail = dto.Mail,
                Cargo = dto.Cargo
            };

            _context.Empleado.Add(empleado);
            await _context.SaveChangesAsync();

            return new EmpleadoResponseDTO
            {
                IdEmpleado = empleado.IdEmpleado,
                Nombre = empleado.Nombre,
                Apellido = empleado.Apellido,
                Documento = empleado.Documento,
                Telefono = empleado.Telefono,
                Mail = empleado.Mail,
                Cargo = empleado.Cargo
            };
        }

        public async Task<EmpleadoResponseDTO> CreateConPerfil(
    EmpleadoConPerfilCreateDTO dto)
        {
            await using var transaccion =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var empleado = new Empleado
                {
                    Nombre = dto.Empleado.Nombre,
                    Apellido = dto.Empleado.Apellido,
                    Documento = dto.Empleado.Documento,
                    Telefono = dto.Empleado.Telefono,
                    Mail = dto.Empleado.Mail,
                    Cargo = dto.Empleado.Cargo
                };

                _context.Empleado.Add(empleado);

                await _context.SaveChangesAsync();

                if (empleado.Cargo == "Veterinario")
                {
                    var veterinario = new Veterinario
                    {
                        IdEmpleado = empleado.IdEmpleado,
                        Especialidad = dto.Especialidad,
                        Matricula = dto.Matricula
                    };

                    _context.Veterinario.Add(veterinario);

                    await _context.SaveChangesAsync();
                }

                await transaccion.CommitAsync();

                return new EmpleadoResponseDTO
                {
                    IdEmpleado = empleado.IdEmpleado,
                    Nombre = empleado.Nombre,
                    Apellido = empleado.Apellido,
                    Documento = empleado.Documento,
                    Telefono = empleado.Telefono,
                    Mail = empleado.Mail,
                    Cargo = empleado.Cargo
                };
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }
        }

        public async Task<EmpleadoResponseDTO?> UpdateConPerfil(
    int id,
    EmpleadoConPerfilUpdateDTO dto)
        {
            await using var transaccion =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var empleado = await _context.Empleado.FindAsync(id);

                if (empleado == null)
                    return null;

                var veterinario = await _context.Veterinario.FindAsync(id);

                empleado.Nombre = dto.Empleado.Nombre;
                empleado.Apellido = dto.Empleado.Apellido;
                empleado.Documento = dto.Empleado.Documento;
                empleado.Telefono = dto.Empleado.Telefono;
                empleado.Mail = dto.Empleado.Mail;
                //empleado.Cargo = dto.Empleado.Cargo;

                if (empleado.Cargo == "Veterinario")
                {
                    if (veterinario == null)
                    {
                        veterinario = new Veterinario
                        {
                            IdEmpleado = id,
                            Especialidad = dto.Especialidad,
                            Matricula = dto.Matricula
                        };

                        _context.Veterinario.Add(veterinario);
                    }
                    else
                    {
                        veterinario.Especialidad = dto.Especialidad;
                        veterinario.Matricula = dto.Matricula;
                    }
                }
                else if (veterinario != null)
                {
                    _context.Veterinario.Remove(veterinario);
                }

                await _context.SaveChangesAsync();

                await transaccion.CommitAsync();

                return new EmpleadoResponseDTO
                {
                    IdEmpleado = empleado.IdEmpleado,
                    Nombre = empleado.Nombre,
                    Apellido = empleado.Apellido,
                    Documento = empleado.Documento,
                    Telefono = empleado.Telefono,
                    Mail = empleado.Mail,
                    Cargo = empleado.Cargo
                };
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> Delete(int id)
        {
            await using var transaccion =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var empleado = await _context.Empleado.FindAsync(id);

                if (empleado == null)
                    return false;

                // Buscar la cuenta de usuario vinculada
                var usuario = await _context.Usuario
                    .FirstOrDefaultAsync(u => u.IdEmpleado == id);

                if (usuario != null)
                    _context.Usuario.Remove(usuario);

                // Buscar y eliminar el perfil de veterinario, si existe
                var veterinario = await _context.Veterinario.FindAsync(id);

                if (veterinario != null)
                    _context.Veterinario.Remove(veterinario);

                // Eliminar el empleado
                _context.Empleado.Remove(empleado);

                await _context.SaveChangesAsync();

                await transaccion.CommitAsync();

                return true;
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }
        }
    }
}