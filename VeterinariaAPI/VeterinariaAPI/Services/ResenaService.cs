
using VeterinariaAPI.DTOs.Resena;
using VeterinariaAPI.Repositories;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Services;

public class ResenaService : IResenaService
{
    private readonly IResenaRepository _repository;

    public ResenaService(IResenaRepository repository)
    {
        _repository = repository;
    }

    public List<ResenaResponseDTO> GetAll()
    {
        return _repository.GetAll();
    }

    public List<ResenaResponseDTO> GetByCliente(int idCliente)
    {
        return _repository.GetByCliente(idCliente);
    }

    public List<ResenaResponseDTO> GetPublicas(int cantidad)
    {
        return _repository.GetPublicas(cantidad);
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

    public ResenaResponseDTO? CreateForCliente(
        int idCliente, ResenaClienteCreateDTO dto)
    {
        return _repository.CreateForCliente(idCliente, dto);
    }

    public ResenaResponseDTO? Update(int id, ResenaUpdateDTO dto)
    {
        return _repository.Update(id, dto);
    }

    public ResenaResponseDTO? UpdateForCliente(
        int id, int idCliente, ResenaClienteUpdateDTO dto)
    {
        return _repository.UpdateForCliente(id, idCliente, dto);
    }

    public bool Delete(int id)
    {
        return _repository.Delete(id);
    }

    public bool DeleteForCliente(int id, int idCliente)
    {
        return _repository.DeleteForCliente(id, idCliente);
    }
}
