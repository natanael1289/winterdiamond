
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Gasto;
using VeterinariaAPI.Repositories;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Services;

public class GastoService : IGastoService
{
    private readonly IGastoRepository _repository;

    public GastoService(IGastoRepository repository)
    {
        _repository = repository;
    }

    public List<GastoResponseDTO> GetAll()
    {
        return _repository.GetAll();
    }

    public async Task<PaginaResultadoDTO<GastoResponseDTO>> BuscarAsync(
        string? concepto,
        string? tipoGasto,
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        int pagina,
        int tamano)
    {
        ValidacionFiltros.Validar(pagina, tamano);

        return await _repository.BuscarAsync(
            concepto?.Trim(),
            tipoGasto?.Trim(),
            fechaDesde,
            fechaHasta,
            pagina,
            tamano);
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
