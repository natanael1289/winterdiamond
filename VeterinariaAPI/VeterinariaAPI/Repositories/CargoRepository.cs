using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Cargo;
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.Models;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Repositories;

public class CargoRepository : ICargoRepository
{
    private readonly VeterinariaContext _context;
    public CargoRepository(VeterinariaContext context) => _context = context;

    private IQueryable<CargoResponseDTO> Consulta() => _context.Cargo.AsNoTracking()
        .Select(c => new CargoResponseDTO
        {
            IdCargo = c.IdCargo,
            Nombre = c.Nombre,
            Descripcion = c.Descripcion,
            Activo = c.Activo,
            CantidadEmpleados = c.Empleados.Count()
        });

    public Task<List<CargoResponseDTO>> GetAll() => Consulta().OrderBy(c => c.Nombre).ToListAsync();

    public Task<PaginaResultadoDTO<CargoResponseDTO>> BuscarAsync(
        string? nombre,
        bool? activo,
        int pagina,
        int tamano)
    {
        IQueryable<CargoResponseDTO> query = Consulta();

        if (!string.IsNullOrWhiteSpace(nombre))
        {
            var texto = nombre.Trim();

            query = query.Where(c =>
                c.Nombre.Contains(texto) ||
                (c.Descripcion != null && c.Descripcion.Contains(texto)));
        }

        if (activo.HasValue)
        {
            query = query.Where(c => c.Activo == activo.Value);
        }

        return Paginacion.PaginarAsync(
            query.OrderBy(c => c.Nombre).ThenBy(c => c.IdCargo),
            pagina,
            tamano);
    }

    public Task<CargoResponseDTO?> GetById(int id) => Consulta().FirstOrDefaultAsync(c => c.IdCargo == id);
    public Task<bool> Existe(string nombre) => _context.Cargo.AnyAsync(c => c.Nombre == nombre);

    public async Task<CargoResponseDTO> Create(CargoCreateDTO dto)
    {
        var cargo = new Cargo { Nombre = dto.Nombre, Descripcion = dto.Descripcion, Activo = true };
        _context.Cargo.Add(cargo);
        await _context.SaveChangesAsync();
        return (await GetById(cargo.IdCargo))!;
    }

    public async Task<CargoResponseDTO?> Update(int id, CargoUpdateDTO dto)
    {
        var cargo = await _context.Cargo.FindAsync(id);
        if (cargo == null) return null;
        cargo.Descripcion = dto.Descripcion;
        cargo.Activo = dto.Activo;
        await _context.SaveChangesAsync();
        return await GetById(id);
    }
}
