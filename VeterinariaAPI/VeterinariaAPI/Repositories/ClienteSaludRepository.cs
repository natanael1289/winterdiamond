using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Turno;
using VeterinariaAPI.DTOs.Vacunacion;
using VeterinariaAPI.DTOs.Receta;
using VeterinariaAPI.DTOs.DetalleReceta;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Repositories;

// Consultas del portal: el filtro de titularidad se ejecuta en la base de datos.
public class ClienteSaludRepository
{
    private readonly VeterinariaContext _context;

    public ClienteSaludRepository(VeterinariaContext context)
    {
        _context = context;
    }

    public Task<List<TurnoResponseDTO>> GetTurnos(int idCliente)
    {
        return _context.Turno.AsNoTracking()
            .Where(t => t.IdMascotaNavigation.IdCliente == idCliente)
            .OrderByDescending(t => t.Fecha).ThenByDescending(t => t.Hora)
            .Select(t => new TurnoResponseDTO
            {
                IdTurno = t.IdTurno,
                Fecha = t.Fecha,
                Hora = t.Hora,
                Estado = t.Estado,
                TipoTurno = t.TipoTurno,
                Motivo = t.Motivo,
                IdMascota = t.IdMascota,
                NombreMascota = t.IdMascotaNavigation.Nombre,
                NombreCliente = t.IdMascotaNavigation.IdClienteNavigation.Nombre
                    + " " + t.IdMascotaNavigation.IdClienteNavigation.Apellido,
                IdServicio = t.IdServicio,
                NombreServicio = t.IdServicioNavigation != null
                    ? t.IdServicioNavigation.Nombre : null,
                IdVeterinario = t.IdVeterinario,
                NombreVeterinario = t.IdVeterinarioNavigation != null
                    ? t.IdVeterinarioNavigation.IdEmpleadoNavigation.Nombre + " "
                        + t.IdVeterinarioNavigation.IdEmpleadoNavigation.Apellido : null
            }).ToListAsync();
    }

    public Task<Turno?> GetTurnoDelCliente(int idCliente, int idTurno) =>
        _context.Turno.FirstOrDefaultAsync(t =>
            t.IdTurno == idTurno &&
            t.IdMascotaNavigation.IdCliente == idCliente);

    public Task<bool> TieneConsulta(int idTurno) =>
        _context.Consulta.AnyAsync(c => c.IdTurno == idTurno);

    public Task SaveChanges() => _context.SaveChangesAsync();

    public Task<List<VacunacionResponseDTO>> GetVacunaciones(int idCliente)
    {
        return _context.Vacunacion.AsNoTracking()
            .Where(v => v.IdMascotaNavigation.IdCliente == idCliente)
            .OrderByDescending(v => v.Fecha)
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
            }).ToListAsync();
    }

    public Task<List<RecetaResponseDTO>> GetRecetas(int idCliente)
    {
        return _context.Receta.AsNoTracking()
            .Where(r => r.IdConsultaNavigation.IdMascotaNavigation.IdCliente == idCliente)
            .OrderByDescending(r => r.Fecha)
            .Select(r => new RecetaResponseDTO
            {
                IdReceta = r.IdReceta,
                Fecha = r.Fecha,
                Indicaciones = r.Indicaciones,
                IdConsulta = r.IdConsulta,
                NombreMascota = r.IdConsultaNavigation.IdMascotaNavigation.Nombre
            }).ToListAsync();
    }

    public async Task<List<DetalleRecetaResponseDTO>?> GetDetalles(int idCliente, int idReceta)
    {
        var propias = _context.Receta.AsNoTracking()
            .Where(r => r.IdReceta == idReceta &&
                r.IdConsultaNavigation.IdMascotaNavigation.IdCliente == idCliente);

        // Una receta ajena y una inexistente reciben el mismo resultado.
        if (!await propias.AnyAsync())
            return null;

        // Se vuelve a filtrar por titularidad también al leer los medicamentos.
        return await (from d in _context.Detallereceta.AsNoTracking()
                      join r in propias on d.IdReceta equals r.IdReceta
                      orderby d.IdDetalleReceta
                      select new DetalleRecetaResponseDTO
                      {
                          IdDetalleReceta = d.IdDetalleReceta,
                          IdReceta = d.IdReceta,
                          IdProducto = d.IdProducto,
                          NombreProducto = d.IdProductoNavigation.Nombre,
                          Cantidad = d.Cantidad,
                          Dosis = d.Dosis,
                          Frecuencia = d.Frecuencia,
                          Duracion = d.Duracion
                      }).ToListAsync();
    }

    public Task<bool> MascotaEsDelCliente(int idCliente, int idMascota) =>
        _context.Mascota.AnyAsync(m => m.IdMascota == idMascota && m.IdCliente == idCliente);

    public Task<bool> ExisteVeterinario(int id) =>
        _context.Veterinario.AnyAsync(v => v.IdEmpleado == id);

    public Task<bool> ExisteServicio(int id) =>
        _context.Servicio.AnyAsync(s => s.IdServicio == id);

    // Catálogos mínimos: no se exponen documentos, teléfonos ni otros datos de empleados.
    public Task<List<OpcionTurnoDTO>> GetVeterinarios() =>
        _context.Veterinario.AsNoTracking()
            .Select(v => new OpcionTurnoDTO
            {
                Id = v.IdEmpleado,
                Nombre = v.IdEmpleadoNavigation.Nombre + " " + v.IdEmpleadoNavigation.Apellido
            }).OrderBy(v => v.Nombre).ToListAsync();

    public Task<List<OpcionTurnoDTO>> GetServicios() =>
        _context.Servicio.AsNoTracking()
            .Select(s => new OpcionTurnoDTO { Id = s.IdServicio, Nombre = s.Nombre })
            .OrderBy(s => s.Nombre).ToListAsync();
}
