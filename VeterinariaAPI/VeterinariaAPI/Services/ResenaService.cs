
using VeterinariaAPI.DTOs.Resena;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Services;

public class ResenaService
{
    private readonly ResenaRepository _repository;

    public ResenaService(ResenaRepository repository)
    {
        _repository = repository;
    }

    public List<ResenaResponseDTO> GetAll()
    {
        return _repository.GetAll();
    }

    public ResenaResponseDTO? GetById(int id)
    {
        return _repository.GetById(id);
    }

    public bool ReferenciasValidas(
        int idCliente, int? idServicioMascota, int? idConsulta)
    {
        return _repository.ReferenciasValidas(
            idCliente, idServicioMascota, idConsulta);
    }

    public ResenaResponseDTO Create(ResenaCreateDTO dto)
    {
        return _repository.Create(dto);
    }

    public ResenaResponseDTO? Update(int id, ResenaUpdateDTO dto)
    {
        return _repository.Update(id, dto);
    }

    public bool Delete(int id)
    {
        return _repository.Delete(id);
    }
}
