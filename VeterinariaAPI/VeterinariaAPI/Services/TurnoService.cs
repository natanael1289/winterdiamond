
using VeterinariaAPI.DTOs.Turno;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Services;

public class TurnoService
{
    private readonly TurnoRepository _repository;

    public TurnoService(TurnoRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<TurnoResponseDTO>> GetAll()
    {
        return await _repository.GetAll();
    }

    public async Task<TurnoResponseDTO?> GetById(int id)
    {
        return await _repository.GetById(id);
    }

    public async Task<TurnoResponseDTO?> Create(TurnoCreateDTO dto)
    {
        return await _repository.Create(dto);
    }

    public async Task<TurnoResponseDTO?> Update(
        int id,
        TurnoUpdateDTO dto)
    {
        return await _repository.Update(id, dto);
    }

    public async Task<TurnoResponseDTO?> Confirmar(int id)
    {
        return await _repository.Confirmar(id);
    }

    public async Task<bool> Delete(int id)
    {
        return await _repository.Delete(id);
    }
}
