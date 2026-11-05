
using VeterinariaAPI.DTOs.Gasto;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Services;

public class GastoService
{
    private readonly GastoRepository _repository;

    public GastoService(GastoRepository repository)
    {
        _repository = repository;
    }

    public List<GastoResponseDTO> GetAll()
    {
        return _repository.GetAll();
    }

    public GastoResponseDTO? GetById(int id)
    {
        return _repository.GetById(id);
    }

    public GastoResponseDTO Create(GastoCreateDTO dto)
    {
        return _repository.Create(dto);
    }

    public GastoResponseDTO? Update(int id, GastoUpdateDTO dto)
    {
        return _repository.Update(id, dto);
    }

    public bool Delete(int id)
    {
        return _repository.Delete(id);
    }
}
