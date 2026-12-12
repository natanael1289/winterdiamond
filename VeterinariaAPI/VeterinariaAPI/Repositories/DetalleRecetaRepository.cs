
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.DetalleReceta;
using VeterinariaAPI.Models;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Repositories;

public class DetalleRecetaRepository : IDetalleRecetaRepository
{
    private readonly VeterinariaContext _context;

    public DetalleRecetaRepository(VeterinariaContext context)
    {
        _context = context;
    }

    public List<DetalleRecetaResponseDTO> GetAll()
    {
        return _context.Detallereceta
            .Select(d => new DetalleRecetaResponseDTO
            {
                IdDetalleReceta = d.IdDetalleReceta,
                IdReceta = d.IdReceta,
                IdProducto = d.IdProducto,
                NombreProducto = d.IdProductoNavigation.Nombre,
                Cantidad = d.Cantidad,
                Dosis = d.Dosis,
                Frecuencia = d.Frecuencia,
                Duracion = d.Duracion
            })
            .ToList();
    }

    public DetalleRecetaResponseDTO? GetById(int id)
    {
        return _context.Detallereceta
            .Where(d => d.IdDetalleReceta == id)
            .Select(d => new DetalleRecetaResponseDTO
            {
                IdDetalleReceta = d.IdDetalleReceta,
                IdReceta = d.IdReceta,
                IdProducto = d.IdProducto,
                NombreProducto = d.IdProductoNavigation.Nombre,
                Cantidad = d.Cantidad,
                Dosis = d.Dosis,
                Frecuencia = d.Frecuencia,
                Duracion = d.Duracion
            })
            .FirstOrDefault();
    }

    public bool ReferenciasValidas(int idProducto)
    {
        return _context.Producto.Any(p => p.IdProducto == idProducto);
    }

    public DetalleRecetaResponseDTO Create(DetalleRecetaCreateDTO dto)
    {
        var detalle = new Detallereceta
        {
            IdReceta = dto.IdReceta,
            IdProducto = dto.IdProducto,
            Cantidad = dto.Cantidad,
            Dosis = dto.Dosis,
            Frecuencia = dto.Frecuencia,
            Duracion = dto.Duracion
        };

        _context.Detallereceta.Add(detalle);
        _context.SaveChanges();

        return GetById(detalle.IdDetalleReceta)!;
    }

    public DetalleRecetaResponseDTO? Update(
        int id, DetalleRecetaUpdateDTO dto)
    {
        var detalle = _context.Detallereceta.Find(id);

        if (detalle == null)
            return null;
        
        detalle.IdProducto = dto.IdProducto;
        detalle.Cantidad = dto.Cantidad;
        detalle.Dosis = dto.Dosis;
        detalle.Frecuencia = dto.Frecuencia;
        detalle.Duracion = dto.Duracion;

        _context.SaveChanges();

        return GetById(id);
    }

    public bool Delete(int id)
    {
        var detalle = _context.Detallereceta.Find(id);

        if (detalle == null)
            return false;

        _context.Detallereceta.Remove(detalle);
        _context.SaveChanges();

        return true;
    }
}
