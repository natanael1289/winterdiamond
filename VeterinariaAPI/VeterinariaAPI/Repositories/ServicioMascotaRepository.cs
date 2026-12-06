
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.ServicioMascota;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Repositories;

public class ServicioMascotaRepository
{
    private readonly VeterinariaContext _context;

    public ServicioMascotaRepository(VeterinariaContext context)
    {
        _context = context;
    }

    public List<ServicioMascotaResponseDTO> GetAll()
    {
        return _context.Serviciomascota
            .Select(sm => new ServicioMascotaResponseDTO
            {
                IdServicioMascota = sm.IdServicioMascota,
                Fecha = sm.Fecha,
                Precio = sm.Precio,
                Observaciones = sm.Observaciones,
                IdMascota = sm.IdMascota,
                NombreMascota = sm.IdMascotaNavigation.Nombre,
                IdServicio = sm.IdServicio,
                NombreServicio = sm.IdServicioNavigation.Nombre,
                IdEmpleado = sm.IdEmpleado,
                NombreEmpleado = sm.IdEmpleadoNavigation.Nombre
                    + " " + sm.IdEmpleadoNavigation.Apellido
            })
            .ToList();
    }

    public ServicioMascotaResponseDTO? GetById(int id)
    {
        return _context.Serviciomascota
            .Where(sm => sm.IdServicioMascota == id)
            .Select(sm => new ServicioMascotaResponseDTO
            {
                IdServicioMascota = sm.IdServicioMascota,
                Fecha = sm.Fecha,
                Precio = sm.Precio,
                Observaciones = sm.Observaciones,
                IdMascota = sm.IdMascota,
                NombreMascota = sm.IdMascotaNavigation.Nombre,
                IdServicio = sm.IdServicio,
                NombreServicio = sm.IdServicioNavigation.Nombre,
                IdEmpleado = sm.IdEmpleado,
                NombreEmpleado = sm.IdEmpleadoNavigation.Nombre
                    + " " + sm.IdEmpleadoNavigation.Apellido
            })
            .FirstOrDefault();
    }

    public List<ServicioMascotaResponseDTO> GetByCliente(int idCliente)
    {
        return _context.Serviciomascota
            .Where(sm => sm.IdMascotaNavigation.IdCliente == idCliente)
            .OrderByDescending(sm => sm.Fecha)
            .Select(sm => new ServicioMascotaResponseDTO
            {
                IdServicioMascota = sm.IdServicioMascota,
                Fecha = sm.Fecha,
                Precio = sm.Precio,
                Observaciones = sm.Observaciones,
                IdMascota = sm.IdMascota,
                NombreMascota = sm.IdMascotaNavigation.Nombre,
                IdServicio = sm.IdServicio,
                NombreServicio = sm.IdServicioNavigation.Nombre,
                IdEmpleado = sm.IdEmpleado,
                NombreEmpleado = sm.IdEmpleadoNavigation.Nombre
                    + " " + sm.IdEmpleadoNavigation.Apellido
            })
            .ToList();
    }

    public bool ReferenciasValidas(
        int idMascota, int idServicio, int idEmpleado)
    {
        return _context.Mascota.Any(m => m.IdMascota == idMascota)
            && _context.Servicio.Any(s => s.IdServicio == idServicio)
            && _context.Empleado.Any(e => e.IdEmpleado == idEmpleado);
    }

    public ServicioMascotaResponseDTO Create(ServicioMascotaCreateDTO dto)
    {
        var registro = new Serviciomascota
        {
            Fecha = dto.Fecha,
            Precio = dto.Precio,
            Observaciones = dto.Observaciones,
            IdMascota = dto.IdMascota,
            IdServicio = dto.IdServicio,
            IdEmpleado = dto.IdEmpleado
        };

        _context.Serviciomascota.Add(registro);
        _context.SaveChanges();

        return GetById(registro.IdServicioMascota)!;
    }

    public ServicioMascotaResponseDTO? Update(
        int id, ServicioMascotaUpdateDTO dto)
    {
        var registro = _context.Serviciomascota.Find(id);

        if (registro == null)
            return null;

        registro.Fecha = dto.Fecha;
        registro.Precio = dto.Precio;
        registro.Observaciones = dto.Observaciones;
        registro.IdMascota = dto.IdMascota;
        registro.IdServicio = dto.IdServicio;
        registro.IdEmpleado = dto.IdEmpleado;

        _context.SaveChanges();

        return GetById(id);
    }

    public bool TieneResenas(int id)
    {
        return _context.Serviciomascota
            .Any(sm => sm.IdServicioMascota == id
                && sm.Resena.Any());
    }

    public bool Delete(int id)
    {
        var registro = _context.Serviciomascota.Find(id);

        if (registro == null)
            return false;

        _context.Serviciomascota.Remove(registro);
        _context.SaveChanges();

        return true;
    }
}
