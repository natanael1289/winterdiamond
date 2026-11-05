
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Resena;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Repositories;

public class ResenaRepository
{
    private readonly VeterinariaContext _context;

    public ResenaRepository(VeterinariaContext context)
    {
        _context = context;
    }

    public List<ResenaResponseDTO> GetAll()
    {
        return _context.Resena
            .Select(r => new ResenaResponseDTO
            {
                IdResena = r.IdResena,
                IdCliente = r.IdCliente,
                NombreCliente = r.IdClienteNavigation.Nombre
                    + " " + r.IdClienteNavigation.Apellido,
                IdServicioMascota = r.IdServicioMascota,
                IdConsulta = r.IdConsulta,
                Calificacion = r.Calificacion,
                Comentario = r.Comentario,
                Fecha = r.Fecha
            })
            .ToList();
    }

    public ResenaResponseDTO? GetById(int id)
    {
        return _context.Resena
            .Where(r => r.IdResena == id)
            .Select(r => new ResenaResponseDTO
            {
                IdResena = r.IdResena,
                IdCliente = r.IdCliente,
                NombreCliente = r.IdClienteNavigation.Nombre
                    + " " + r.IdClienteNavigation.Apellido,
                IdServicioMascota = r.IdServicioMascota,
                IdConsulta = r.IdConsulta,
                Calificacion = r.Calificacion,
                Comentario = r.Comentario,
                Fecha = r.Fecha
            })
            .FirstOrDefault();
    }

    public bool ReferenciasValidas(
        int idCliente, int? idServicioMascota, int? idConsulta)
    {
        if (!_context.Cliente.Any(c => c.IdCliente == idCliente))
            return false;

        if (idServicioMascota.HasValue == idConsulta.HasValue)
            return false;

        if (idServicioMascota.HasValue &&
            !_context.Serviciomascota.Any(
                sm => sm.IdServicioMascota == idServicioMascota.Value))
            return false;

        if (idConsulta.HasValue &&
            !_context.Consulta.Any(
                c => c.IdConsulta == idConsulta.Value))
            return false;

        return true;
    }

    public ResenaResponseDTO Create(ResenaCreateDTO dto)
    {
        var resena = new Resena
        {
            IdCliente = dto.IdCliente,
            IdServicioMascota = dto.IdServicioMascota,
            IdConsulta = dto.IdConsulta,
            Calificacion = dto.Calificacion,
            Comentario = dto.Comentario,
            Fecha = dto.Fecha
        };

        _context.Resena.Add(resena);
        _context.SaveChanges();

        return GetById(resena.IdResena)!;
    }

    public ResenaResponseDTO? Update(int id, ResenaUpdateDTO dto)
    {
        var resena = _context.Resena.Find(id);

        if (resena == null)
            return null;

        resena.IdCliente = dto.IdCliente;
        resena.IdServicioMascota = dto.IdServicioMascota;
        resena.IdConsulta = dto.IdConsulta;
        resena.Calificacion = dto.Calificacion;
        resena.Comentario = dto.Comentario;
        resena.Fecha = dto.Fecha;

        _context.SaveChanges();

        return GetById(id);
    }

    public bool Delete(int id)
    {
        var resena = _context.Resena.Find(id);

        if (resena == null)
            return false;

        _context.Resena.Remove(resena);
        _context.SaveChanges();

        return true;
    }
}
