using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Cargo;
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Interfaces;

public interface ICargoRepository
{
    Task<PaginaResultadoDTO<CargoResponseDTO>> BuscarAsync(
        string? nombre,
        bool? activo,
        int pagina,
        int tamano);

    Task<List<CargoResponseDTO>> GetAll();
    Task<CargoResponseDTO?> GetById(int id);
    Task<bool> Existe(string nombre);
    Task<CargoResponseDTO> Create(CargoCreateDTO dto);
    Task<CargoResponseDTO?> Update(int id, CargoUpdateDTO dto);
}
