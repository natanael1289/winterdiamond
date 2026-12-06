
using VeterinariaAPI.DTOs.ServicioMascota;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Services;

public class ServicioMascotaService
{
    private readonly ServicioMascotaRepository _repository;

    public ServicioMascotaService(ServicioMascotaRepository repository)
    {
        _repository = repository;
    }

    public List<ServicioMascotaResponseDTO> GetAll()
    {
        return _repository.GetAll();
    }

    public ServicioMascotaResponseDTO? GetById(int id)
    {
        return _repository.GetById(id);
    }

    public List<ServicioMascotaResponseDTO> GetByCliente(int idCliente)
    {
        return _repository.GetByCliente(idCliente);
    }

    public bool ReferenciasValidas(
        int idMascota, int idServicio, int idEmpleado)
    {
        return _repository.ReferenciasValidas(
            idMascota, idServicio, idEmpleado);
    }

    public ServicioMascotaResponseDTO Create(ServicioMascotaCreateDTO dto)
    {
        return _repository.Create(dto);
    }

    public ServicioMascotaResponseDTO? Update(
        int id, ServicioMascotaUpdateDTO dto)
    {
        return _repository.Update(id, dto);
    }

    public bool TieneResenas(int id)
    {
        return _repository.TieneResenas(id);
    }

    public bool Delete(int id)
    {
        return _repository.Delete(id);
    }
}
