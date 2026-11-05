
using VeterinariaAPI.DTOs.Servicio;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Services;

public class ServicioService
{
    private readonly ServicioRepository _repository;

    public ServicioService(ServicioRepository repository)
    {
        _repository = repository;
    }

    public List<ServicioResponseDTO> GetAll()
    {
        return _repository.GetAll();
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
