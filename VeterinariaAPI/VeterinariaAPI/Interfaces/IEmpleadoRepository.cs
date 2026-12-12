using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Empleado;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Interfaces;

public interface IEmpleadoRepository
{
    Task<PaginaResultadoDTO<EmpleadoResponseDTO>> BuscarAsync(
        string? nombre,
        string? cargo,
        int pagina,
        int tamano);

    Task<List<EmpleadoResponseDTO>> GetAll();
    Task<EmpleadoResponseDTO?> GetById(int id);
    Task<EmpleadoResponseDTO> Create(EmpleadoCreateDTO dto);
    Task<EmpleadoResponseDTO> CreateConPerfil(EmpleadoConPerfilCreateDTO dto);
    Task<EmpleadoResponseDTO?> UpdateConPerfil(int id, EmpleadoConPerfilUpdateDTO dto);
    Task<bool> Delete(int id);
}
