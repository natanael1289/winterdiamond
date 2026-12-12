using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Servicio;
using VeterinariaAPI.Models;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Repositories;

public class ServicioRepository : IServicioRepository
{
    private readonly VeterinariaContext _context;

    public ServicioRepository(VeterinariaContext context)
    {
        _context = context;
    }

    public List<ServicioResponseDTO> GetAll()
    {
        return _context.Servicio
            .Select(s => new ServicioResponseDTO
            {
                IdServicio = s.IdServicio,
                Nombre = s.Nombre,
                Descripcion = s.Descripcion,
                Precio = s.Precio
            })
            .ToList();
    }

    public async Task<PaginaResultadoDTO<ServicioResponseDTO>> BuscarAsync(
        string? nombre,
        string? descripcion,
        int pagina,
        int tamano)
    {
        IQueryable<Servicio> query = _context.Servicio.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(nombre))
        {
            var texto = nombre.Trim();

            query = query.Where(s => s.Nombre.Contains(texto));
        }

        if (!string.IsNullOrWhiteSpace(descripcion))
        {
            var texto = descripcion.Trim();

            query = query.Where(s =>
                s.Descripcion != null && s.Descripcion.Contains(texto));
        }

        return await Paginacion.PaginarAsync(
            query
                .OrderBy(s => s.Nombre)
                .ThenBy(s => s.IdServicio)
                .Select(s => new ServicioResponseDTO
                {
                    IdServicio = s.IdServicio,
                    Nombre = s.Nombre,
                    Descripcion = s.Descripcion,
                    Precio = s.Precio
                }),
            pagina,
            tamano);
    }

    public ServicioResponseDTO? GetById(int id)
    {
        return _context.Servicio
            .Where(s => s.IdServicio == id)
            .Select(s => new ServicioResponseDTO
            {
                IdServicio = s.IdServicio,
                Nombre = s.Nombre,
                Descripcion = s.Descripcion,
                Precio = s.Precio
            })
            .FirstOrDefault();
    }

    public ServicioResponseDTO Create(ServicioCreateDTO dto)
    {
        var servicio = new Servicio
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion,
            Precio = dto.Precio
        };

        _context.Servicio.Add(servicio);
        _context.SaveChanges();

        return new ServicioResponseDTO
        {
            IdServicio = servicio.IdServicio,
            Nombre = servicio.Nombre,
            Descripcion = servicio.Descripcion,
            Precio = servicio.Precio
        };
    }

    public ServicioResponseDTO? Update(int id, ServicioUpdateDTO dto)
    {
        var servicio = _context.Servicio.Find(id);

        if (servicio == null)
            return null;

        servicio.Nombre = dto.Nombre;
        servicio.Descripcion = dto.Descripcion;
        servicio.Precio = dto.Precio;

        _context.SaveChanges();

        return new ServicioResponseDTO
        {
            IdServicio = servicio.IdServicio,
            Nombre = servicio.Nombre,
            Descripcion = servicio.Descripcion,
            Precio = servicio.Precio
        };
    }

    public bool EstaEnUso(int id)
    {
        return _context.Serviciomascota
            .Any(sm => sm.IdServicio == id);
    }

    public bool Delete(int id)
    {
        var servicio = _context.Servicio.Find(id);

        if (servicio == null)
            return false;

        _context.Servicio.Remove(servicio);
        _context.SaveChanges();

        return true;
    }
}
