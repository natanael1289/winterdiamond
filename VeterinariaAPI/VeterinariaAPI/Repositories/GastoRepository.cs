
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Gasto;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Repositories;

public class GastoRepository
{
    private readonly VeterinariaContext _context;

    public GastoRepository(VeterinariaContext context)
    {
        _context = context;
    }

    public List<GastoResponseDTO> GetAll()
    {
        return _context.Gasto
            .Select(g => new GastoResponseDTO
            {
                IdGasto = g.IdGasto,
                Fecha = g.Fecha,
                Concepto = g.Concepto,
                Importe = g.Importe,
                TipoGasto = g.TipoGasto
            })
            .ToList();
    }

    public GastoResponseDTO? GetById(int id)
    {
        return _context.Gasto
            .Where(g => g.IdGasto == id)
            .Select(g => new GastoResponseDTO
            {
                IdGasto = g.IdGasto,
                Fecha = g.Fecha,
                Concepto = g.Concepto,
                Importe = g.Importe,
                TipoGasto = g.TipoGasto
            })
            .FirstOrDefault();
    }

    public GastoResponseDTO Create(GastoCreateDTO dto)
    {
        var gasto = new Gasto
        {
            Fecha = dto.Fecha,
            Concepto = dto.Concepto,
            Importe = dto.Importe,
            TipoGasto = dto.TipoGasto
        };

        _context.Gasto.Add(gasto);
        _context.SaveChanges();

        return GetById(gasto.IdGasto)!;
    }

    public GastoResponseDTO? Update(int id, GastoUpdateDTO dto)
    {
        var gasto = _context.Gasto.Find(id);

        if (gasto == null)
            return null;

        gasto.Fecha = dto.Fecha;
        gasto.Concepto = dto.Concepto;
        gasto.Importe = dto.Importe;
        gasto.TipoGasto = dto.TipoGasto;

        _context.SaveChanges();

        return GetById(id);
    }

    public bool Delete(int id)
    {
        var gasto = _context.Gasto.Find(id);

        if (gasto == null)
            return false;

        _context.Gasto.Remove(gasto);
        _context.SaveChanges();

        return true;
    }
}
