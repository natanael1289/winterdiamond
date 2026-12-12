
using VeterinariaAPI.DTOs.DetalleReceta;
using VeterinariaAPI.Repositories;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Services;

public class DetalleRecetaService : IDetalleRecetaService
{
    private readonly IDetalleRecetaRepository _repository;

    public DetalleRecetaService(IDetalleRecetaRepository repository)
    {
        _repository = repository;
    }

    public List<DetalleRecetaResponseDTO> GetAll()
    {
        return _repository.GetAll();
    }

    public DetalleRecetaResponseDTO? GetById(int id)
    {
        return _repository.GetById(id);
    }

    public bool ReferenciasValidas(int idProducto)
    {
        return _repository.ReferenciasValidas(idProducto);
    }

    public DetalleRecetaResponseDTO Create(DetalleRecetaCreateDTO dto)
    {
        return _repository.Create(dto);
    }

    public DetalleRecetaResponseDTO? Update(
        int id, DetalleRecetaUpdateDTO dto)
    {
        return _repository.Update(id, dto);
    }

    public bool Delete(int id)
    {
        return _repository.Delete(id);
    }
}
