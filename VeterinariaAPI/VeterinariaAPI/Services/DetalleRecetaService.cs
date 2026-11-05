
using VeterinariaAPI.DTOs.DetalleReceta;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Services;

public class DetalleRecetaService
{
    private readonly DetalleRecetaRepository _repository;

    public DetalleRecetaService(DetalleRecetaRepository repository)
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

    public bool ReferenciasValidas(int idReceta, int idProducto)
    {
        return _repository.ReferenciasValidas(idReceta, idProducto);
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
