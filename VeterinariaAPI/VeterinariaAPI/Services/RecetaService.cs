
using VeterinariaAPI.DTOs.Receta;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Services;

public class RecetaService
{
    private readonly RecetaRepository _repository;

    public RecetaService(RecetaRepository repository)
    {
        _repository = repository;
    }

    public List<RecetaResponseDTO> GetAll()
    {
        return _repository.GetAll();
    }

    public RecetaResponseDTO? GetById(int id)
    {
        return _repository.GetById(id);
    }

    public bool ConsultaDisponible(int idConsulta, int? idRecetaExcluir = null)
    {
        return _repository.ConsultaDisponible(idConsulta, idRecetaExcluir);
    }

    public RecetaResponseDTO Create(RecetaCreateDTO dto)
    {
        return _repository.Create(dto);
    }

    public RecetaResponseDTO? Update(int id, RecetaUpdateDTO dto)
    {
        return _repository.Update(id, dto);
    }

    public bool TieneDetalles(int id)
    {
        return _repository.TieneDetalles(id);
    }

    public bool Delete(int id)
    {
        return _repository.Delete(id);
    }
}
