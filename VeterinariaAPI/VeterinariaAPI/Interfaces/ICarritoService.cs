using VeterinariaAPI.DTOs.Carrito;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Interfaces;

public interface ICarritoService
{
    Task<List<CarritoResponseDTO>> GetAll(string? orden = null);
    Task<CarritoResponseDTO?> GetById(int id);
    Task<CarritoResponseDTO?> GetByCliente(int idCliente);
    Task<CarritoResponseDTO?> GetOrCreateByCliente(int idCliente);
    Task<CarritoResponseDTO?> Create(CarritoCreateDTO dto);
    Task<CarritoResponseDTO?> Update(
            int id, CarritoUpdateDTO dto);
    Task<bool> Delete(int id);
}
