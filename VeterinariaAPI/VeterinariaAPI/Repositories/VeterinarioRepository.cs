using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Veterinario;
using VeterinariaAPI.Models;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Repositories
{
    public class VeterinarioRepository : IVeterinarioRepository
    {
        private readonly VeterinariaContext _context;

        public VeterinarioRepository(VeterinariaContext context)
        {
            _context = context;
        }

        public async Task<List<VeterinarioResponseDTO>> GetAll()
        {
            return await _context.Veterinario
                .Select(v => new VeterinarioResponseDTO
                {
                    IdEmpleado = v.IdEmpleado,
                    Especialidad = v.Especialidad,
                    Matricula = v.Matricula,
                    NombreEmpleado = v.IdEmpleadoNavigation.Nombre,
                    ApellidoEmpleado = v.IdEmpleadoNavigation.Apellido
                })
                .ToListAsync();
        }

        public async Task<VeterinarioResponseDTO?> GetById(int id)
        {
            return await _context.Veterinario
                .Where(v => v.IdEmpleado == id)
                .Select(v => new VeterinarioResponseDTO
                {
                    IdEmpleado = v.IdEmpleado,
                    Especialidad = v.Especialidad,
                    Matricula = v.Matricula,
                    NombreEmpleado = v.IdEmpleadoNavigation.Nombre,
                    ApellidoEmpleado = v.IdEmpleadoNavigation.Apellido
                })
                .FirstOrDefaultAsync();
        }

        public async Task<VeterinarioResponseDTO?> Create(VeterinarioCreateDTO dto)
        {
            var empleado = await _context.Empleado.FindAsync(dto.IdEmpleado);

            if (empleado == null)
                return null;

            var veterinario = new Veterinario
            {
                IdEmpleado = dto.IdEmpleado,
                Especialidad = dto.Especialidad,
                Matricula = dto.Matricula
            };

            _context.Veterinario.Add(veterinario);
            await _context.SaveChangesAsync();

            return new VeterinarioResponseDTO
            {
                IdEmpleado = veterinario.IdEmpleado,
                Especialidad = veterinario.Especialidad,
                Matricula = veterinario.Matricula
            };
        }

        public async Task<VeterinarioResponseDTO?> Update(
            int id,
            VeterinarioUpdateDTO dto)
        {
            var veterinario = await _context.Veterinario.FindAsync(id);

            if (veterinario == null)
                return null;

            veterinario.Especialidad = dto.Especialidad;
            veterinario.Matricula = dto.Matricula;

            await _context.SaveChangesAsync();

            return new VeterinarioResponseDTO
            {
                IdEmpleado = veterinario.IdEmpleado,
                Especialidad = veterinario.Especialidad,
                Matricula = veterinario.Matricula
            };
        }

        public async Task<bool> Delete(int id)
        {
            var veterinario = await _context.Veterinario.FindAsync(id);

            if (veterinario == null)
                return false;

            _context.Veterinario.Remove(veterinario);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
