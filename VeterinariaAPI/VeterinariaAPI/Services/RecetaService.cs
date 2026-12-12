
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Receta;
using VeterinariaAPI.Repositories;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Services;

public class RecetaService : IRecetaService
{
    private readonly IRecetaRepository _repository;

    public RecetaService(IRecetaRepository repository)
    {
        _repository = repository;
    }

    public List<RecetaResponseDTO> GetAll()
    {
        return _repository.GetAll();
    }

    public async Task<PaginaResultadoDTO<RecetaResponseDTO>> BuscarAsync(
        string? nombre,
        int? idConsulta,
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        int pagina,
        int tamano)
    {
        ValidacionFiltros.Validar(pagina, tamano);

        return await _repository.BuscarAsync(
            nombre?.Trim(),
            idConsulta,
            fechaDesde,
            fechaHasta,
            pagina,
            tamano);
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
