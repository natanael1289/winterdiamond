
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Receta;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Repositories;

public class RecetaRepository
{
    private readonly VeterinariaContext _context;

    public RecetaRepository(VeterinariaContext context)
    {
        _context = context;
    }

    public List<RecetaResponseDTO> GetAll()
    {
        return _context.Receta
            .Select(r => new RecetaResponseDTO
            {
                IdReceta = r.IdReceta,
                Fecha = r.Fecha,
                Indicaciones = r.Indicaciones,
                IdConsulta = r.IdConsulta,
                NombreMascota = r.IdConsultaNavigation
                    .IdMascotaNavigation.Nombre
            })
            .ToList();
    }

    public RecetaResponseDTO? GetById(int id)
    {
        return _context.Receta
            .Where(r => r.IdReceta == id)
            .Select(r => new RecetaResponseDTO
            {
                IdReceta = r.IdReceta,
                Fecha = r.Fecha,
                Indicaciones = r.Indicaciones,
                IdConsulta = r.IdConsulta,
                NombreMascota = r.IdConsultaNavigation
                    .IdMascotaNavigation.Nombre
            })
            .FirstOrDefault();
    }

    public bool ConsultaDisponible(int idConsulta, int? idRecetaExcluir = null)
    {
        if (!_context.Consulta.Any(c => c.IdConsulta == idConsulta))
            return false;

        return !_context.Receta.Any(r =>
            r.IdConsulta == idConsulta &&
            (!idRecetaExcluir.HasValue || r.IdReceta != idRecetaExcluir.Value));
    }

    public RecetaResponseDTO Create(RecetaCreateDTO dto)
    {
        var receta = new Receta
        {
            Fecha = dto.Fecha,
            Indicaciones = dto.Indicaciones,
            IdConsulta = dto.IdConsulta
        };

        _context.Receta.Add(receta);
        _context.SaveChanges();

        return GetById(receta.IdReceta)!;
    }

    public RecetaResponseDTO? Update(int id, RecetaUpdateDTO dto)
    {
        var receta = _context.Receta.Find(id);

        if (receta == null)
            return null;

        receta.Fecha = dto.Fecha;
        receta.Indicaciones = dto.Indicaciones;
        receta.IdConsulta = dto.IdConsulta;

        _context.SaveChanges();

        return GetById(id);
    }

    public bool TieneDetalles(int id)
    {
        return _context.Detallereceta
            .Any(d => d.IdReceta == id);
    }

    public bool Delete(int id)
    {
        var receta = _context.Receta.Find(id);

        if (receta == null)
            return false;

        _context.Receta.Remove(receta);
        _context.SaveChanges();

        return true;
    }
}
