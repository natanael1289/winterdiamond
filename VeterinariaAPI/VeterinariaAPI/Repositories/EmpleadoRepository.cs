using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Empleado;
using VeterinariaAPI.Models;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Repositories;

public class EmpleadoRepository : IEmpleadoRepository
{
    private readonly VeterinariaContext _context;
    public EmpleadoRepository(VeterinariaContext context) => _context = context;

    private IQueryable<EmpleadoResponseDTO> Consulta() => _context.Empleado.AsNoTracking()
        .Select(e => new EmpleadoResponseDTO
        {
            IdEmpleado = e.IdEmpleado,
            Nombre = e.Nombre,
            Apellido = e.Apellido,
            Documento = e.Documento,
            Telefono = e.Telefono,
            Mail = e.Mail,
            Cargo = e.Cargo
        });

    public Task<List<EmpleadoResponseDTO>> GetAll() => Consulta().ToListAsync();

    public Task<PaginaResultadoDTO<EmpleadoResponseDTO>> BuscarAsync(
        string? nombre,
        string? cargo,
        int pagina,
        int tamano)
    {
        IQueryable<Empleado> query = _context.Empleado.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(nombre))
        {
            var texto = nombre.Trim();

            query = query.Where(e =>
                e.Nombre.Contains(texto) ||
                e.Apellido.Contains(texto) ||
                (e.Documento != null && e.Documento.Contains(texto)));
        }

        if (!string.IsNullOrWhiteSpace(cargo))
        {
            var texto = cargo.Trim();

            query = query.Where(e => e.Cargo == texto);
        }

        return Paginacion.PaginarAsync(
            query
                .OrderBy(e => e.Apellido)
                .ThenBy(e => e.Nombre)
                .ThenBy(e => e.IdEmpleado)
                .Select(e => new EmpleadoResponseDTO
                {
                    IdEmpleado = e.IdEmpleado,
                    Nombre = e.Nombre,
                    Apellido = e.Apellido,
                    Documento = e.Documento,
                    Telefono = e.Telefono,
                    Mail = e.Mail,
                    Cargo = e.Cargo
                }),
            pagina,
            tamano);
    }

    public Task<EmpleadoResponseDTO?> GetById(int id) => Consulta().FirstOrDefaultAsync(e => e.IdEmpleado == id);

    private async Task<string> CargoActivo(string nombre)
    {
        var cargo = await _context.Cargo.AsNoTracking()
            .SingleOrDefaultAsync(c => c.Nombre == nombre.Trim() && c.Activo);
        if (cargo == null) throw new ArgumentException("Seleccioná un cargo activo del catálogo.");
        return cargo.Nombre;
    }

    private static Empleado NuevoEmpleado(EmpleadoCreateDTO dto, string cargo) => new()
    {
        Nombre = dto.Nombre,
        Apellido = dto.Apellido,
        Documento = dto.Documento,
        Telefono = dto.Telefono,
        Mail = dto.Mail,
        Cargo = cargo
    };

    public async Task<EmpleadoResponseDTO> Create(EmpleadoCreateDTO dto)
    {
        var cargo = await CargoActivo(dto.Cargo);
        if (cargo == "Veterinario") throw new ArgumentException("Registrá al veterinario utilizando el formulario con perfil profesional.");
        var empleado = NuevoEmpleado(dto, cargo);
        _context.Empleado.Add(empleado);
        await _context.SaveChangesAsync();
        return (await GetById(empleado.IdEmpleado))!;
    }

    public async Task<EmpleadoResponseDTO> CreateConPerfil(EmpleadoConPerfilCreateDTO dto)
    {
        await using var transaccion = await _context.Database.BeginTransactionAsync();
        var cargo = await CargoActivo(dto.Empleado.Cargo);
        var empleado = NuevoEmpleado(dto.Empleado, cargo);
        _context.Empleado.Add(empleado);
        await _context.SaveChangesAsync();
        if (cargo == "Veterinario")
        {
            _context.Veterinario.Add(new Veterinario
            {
                IdEmpleado = empleado.IdEmpleado,
                Especialidad = dto.Especialidad,
                Matricula = dto.Matricula
            });
            await _context.SaveChangesAsync();
        }
        await transaccion.CommitAsync();
        return (await GetById(empleado.IdEmpleado))!;
    }

    public async Task<EmpleadoResponseDTO?> UpdateConPerfil(int id, EmpleadoConPerfilUpdateDTO dto)
    {
        await using var transaccion = await _context.Database.BeginTransactionAsync();
        var empleado = await _context.Empleado.FindAsync(id);
        if (empleado == null) return null;
        var veterinario = await _context.Veterinario.FindAsync(id);
        if (dto.Empleado.Cargo != empleado.Cargo)
        {
            var nuevoCargo = await CargoActivo(dto.Empleado.Cargo);
            if (nuevoCargo != empleado.Cargo)
            {
                if (empleado.Cargo == "Veterinario" || nuevoCargo == "Veterinario" || veterinario != null)
                    throw new ArgumentException("El cambio de cargo de un veterinario requiere revisar su perfil y sus registros clínicos.");
                if (await _context.Usuario.AnyAsync(u => u.IdEmpleado == id))
                    throw new ArgumentException("Este empleado tiene una cuenta vinculada. El cambio de cargo requiere revisar sus permisos.");
                empleado.Cargo = nuevoCargo;
            }
        }
        empleado.Nombre = dto.Empleado.Nombre;
        empleado.Apellido = dto.Empleado.Apellido;
        empleado.Documento = dto.Empleado.Documento;
        empleado.Telefono = dto.Empleado.Telefono;
        empleado.Mail = dto.Empleado.Mail;
        if (empleado.Cargo == "Veterinario")
        {
            if (veterinario == null)
            {
                veterinario = new Veterinario { IdEmpleado = id, Especialidad = dto.Especialidad, Matricula = dto.Matricula };
                _context.Veterinario.Add(veterinario);
            }
            else
            {
                veterinario.Especialidad = dto.Especialidad;
                veterinario.Matricula = dto.Matricula;
            }
        }
        await _context.SaveChangesAsync();
        await transaccion.CommitAsync();
        return await GetById(id);
    }

    public async Task<bool> Delete(int id)
    {
        await using var transaccion = await _context.Database.BeginTransactionAsync();
        var empleado = await _context.Empleado.FindAsync(id);
        if (empleado == null) return false;
        var usuario = await _context.Usuario.FirstOrDefaultAsync(u => u.IdEmpleado == id);
        if (usuario != null) _context.Usuario.Remove(usuario);
        var veterinario = await _context.Veterinario.FindAsync(id);
        if (veterinario != null) _context.Veterinario.Remove(veterinario);
        _context.Empleado.Remove(empleado);
        await _context.SaveChangesAsync();
        await transaccion.CommitAsync();
        return true;
    }
}
