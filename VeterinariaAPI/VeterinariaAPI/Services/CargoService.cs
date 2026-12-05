using VeterinariaAPI.DTOs.Cargo;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Services;

public class CargoService
{
    private readonly CargoRepository _repository;
    public CargoService(CargoRepository repository) => _repository = repository;
    public Task<List<CargoResponseDTO>> GetAll() => _repository.GetAll();
    public Task<CargoResponseDTO?> GetById(int id) => _repository.GetById(id);

    public async Task<CargoResponseDTO> Create(CargoCreateDTO dto)
    {
        dto.Nombre = dto.Nombre.Trim();
        dto.Descripcion = dto.Descripcion?.Trim();
        if (string.IsNullOrWhiteSpace(dto.Nombre)) throw new ArgumentException("Ingresá el nombre del cargo.");
        if (await _repository.Existe(dto.Nombre)) throw new InvalidOperationException("Ya existe un cargo con ese nombre.");
        return await _repository.Create(dto);
    }

    public async Task<CargoResponseDTO?> Update(int id, CargoUpdateDTO dto)
    {
        var cargo = await _repository.GetById(id);
        if (cargo == null) return null;
        if (!dto.Activo && (cargo.Nombre == "Veterinario" || cargo.Nombre == "Recepcionista"))
            throw new ArgumentException("Los cargos base no pueden desactivarse.");
        dto.Descripcion = dto.Descripcion?.Trim();
        return await _repository.Update(id, dto);
    }
}
