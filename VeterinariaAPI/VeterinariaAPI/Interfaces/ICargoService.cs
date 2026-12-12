using VeterinariaAPI.DTOs.Cargo;
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Interfaces;

public interface ICargoService
{
    Task<PaginaResultadoDTO<CargoResponseDTO>> BuscarAsync(
        string? nombre,
        bool? activo,
        int pagina,
        int tamano);

    Task<List<CargoResponseDTO>> GetAll();
    Task<CargoResponseDTO?> GetById(int id);
    Task<CargoResponseDTO> Create(CargoCreateDTO dto);
    Task<CargoResponseDTO?> Update(int id, CargoUpdateDTO dto);
}
