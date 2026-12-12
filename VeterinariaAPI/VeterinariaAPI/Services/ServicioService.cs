
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Servicio;
using VeterinariaAPI.Repositories;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Services;

public class ServicioService : IServicioService
{
    private readonly IServicioRepository _repository;

    public ServicioService(IServicioRepository repository)
    {
        _repository = repository;
    }

    public List<ServicioResponseDTO> GetAll()
    {
        return _repository.GetAll();
    }

    public async Task<PaginaResultadoDTO<ServicioResponseDTO>> BuscarAsync(
        string? nombre,
        string? descripcion,
        int pagina,
        int tamano)
    {
        ValidacionFiltros.Validar(pagina, tamano);

        return await _repository.BuscarAsync(
            nombre?.Trim(),
            descripcion?.Trim(),
            pagina,
            tamano);
    }

    public ServicioResponseDTO? GetById(int id)
    {
        return _repository.GetById(id);
    }

    public ServicioResponseDTO Create(ServicioCreateDTO dto)
    {
        return _repository.Create(dto);
    }

    public ServicioResponseDTO? Update(int id, ServicioUpdateDTO dto)
    {
        return _repository.Update(id, dto);
    }

    public bool EstaEnUso(int id)
    {
        return _repository.EstaEnUso(id);
    }

    public bool Delete(int id)
    {
        return _repository.Delete(id);
    }
}
