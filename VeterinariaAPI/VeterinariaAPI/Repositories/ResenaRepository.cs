
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Resena;
using VeterinariaAPI.Models;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Repositories;

public class ResenaRepository : IResenaRepository
{
    private readonly VeterinariaContext _context;

    public ResenaRepository(VeterinariaContext context)
    {
        _context = context;
    }

    private static readonly Expression<Func<Resena, ResenaResponseDTO>> Proyeccion =
        r => new ResenaResponseDTO
        {
            IdResena = r.IdResena,
            IdCliente = r.IdCliente,
            NombreCliente = r.IdClienteNavigation.Nombre
                + " " + r.IdClienteNavigation.Apellido,
            IdServicioMascota = r.IdServicioMascota,
            IdConsulta = r.IdConsulta,
            NombreServicio = r.IdServicioMascotaNavigation != null
                ? r.IdServicioMascotaNavigation.IdServicioNavigation.Nombre
                : null,
            NombreConsulta = r.IdConsultaNavigation != null
                ? r.IdConsultaNavigation.IdTipoConsultaNavigation.Nombre
                : null,
            Calificacion = r.Calificacion,
            Comentario = r.Comentario,
            Fecha = r.Fecha
        };

    public List<ResenaResponseDTO> GetAll()
    {
        return _context.Resena
            .OrderByDescending(r => r.Fecha)
            .Select(Proyeccion)
            .ToList();
    }

    public List<ResenaResponseDTO> GetByCliente(int idCliente)
    {
        return _context.Resena
            .Where(r => r.IdCliente == idCliente)
            .OrderByDescending(r => r.Fecha)
            .Select(Proyeccion)
            .ToList();
    }

    public List<ResenaResponseDTO> GetPublicas(int cantidad)
    {
        return _context.Resena
            .OrderByDescending(r => r.Fecha)
            .Take(cantidad)
            .Select(Proyeccion)
            .ToList();
    }

    public ResenaResponseDTO? GetById(int id)
    {
        return _context.Resena
            .Where(r => r.IdResena == id)
            .Select(Proyeccion)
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

    public bool ReferenciaPerteneceAlCliente(
        int idCliente, int? idServicioMascota, int? idConsulta)
    {
        if (idServicioMascota.HasValue)
        {
            return _context.Serviciomascota.Any(sm =>
                sm.IdServicioMascota == idServicioMascota.Value &&
                sm.IdMascotaNavigation.IdCliente == idCliente);
        }

        if (idConsulta.HasValue)
        {
            return _context.Consulta.Any(c =>
                c.IdConsulta == idConsulta.Value &&
                c.IdMascotaNavigation.IdCliente == idCliente);
        }

        return false;
    }

    public bool ExisteResenaDeReferencia(
        int idCliente,
        int? idServicioMascota,
        int? idConsulta,
        int? excluirIdResena = null)
    {
        return _context.Resena.Any(r =>
            r.IdCliente == idCliente &&
            (excluirIdResena == null || r.IdResena != excluirIdResena) &&
            ((idServicioMascota.HasValue &&
              r.IdServicioMascota == idServicioMascota.Value) ||
             (idConsulta.HasValue &&
              r.IdConsulta == idConsulta.Value)));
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

    public ResenaResponseDTO? CreateForCliente(
        int idCliente, ResenaClienteCreateDTO dto)
    {
        if (!ReferenciasValidas(
                idCliente, dto.IdServicioMascota, dto.IdConsulta))
            return null;

        if (!ReferenciaPerteneceAlCliente(
                idCliente, dto.IdServicioMascota, dto.IdConsulta))
            return null;

        if (ExisteResenaDeReferencia(
                idCliente, dto.IdServicioMascota, dto.IdConsulta))
            return null;

        var resena = new Resena
        {
            IdCliente = idCliente,
            IdServicioMascota = dto.IdServicioMascota,
            IdConsulta = dto.IdConsulta,
            Calificacion = dto.Calificacion,
            Comentario = dto.Comentario,
            Fecha = DateTime.Now
        };

        _context.Resena.Add(resena);
        _context.SaveChanges();

        return GetById(resena.IdResena);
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

    public ResenaResponseDTO? UpdateForCliente(
        int id, int idCliente, ResenaClienteUpdateDTO dto)
    {
        var resena = _context.Resena.Find(id);

        if (resena == null || resena.IdCliente != idCliente)
            return null;

        if (!ReferenciasValidas(
                idCliente, dto.IdServicioMascota, dto.IdConsulta))
            return null;

        if (!ReferenciaPerteneceAlCliente(
                idCliente, dto.IdServicioMascota, dto.IdConsulta))
            return null;

        if (ExisteResenaDeReferencia(
                idCliente,
                dto.IdServicioMascota,
                dto.IdConsulta,
                excluirIdResena: id))
            return null;

        resena.IdServicioMascota = dto.IdServicioMascota;
        resena.IdConsulta = dto.IdConsulta;
        resena.Calificacion = dto.Calificacion;
        resena.Comentario = dto.Comentario;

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

    public bool DeleteForCliente(int id, int idCliente)
    {
        var resena = _context.Resena.Find(id);

        if (resena == null || resena.IdCliente != idCliente)
            return false;

        _context.Resena.Remove(resena);
        _context.SaveChanges();

        return true;
    }
}
