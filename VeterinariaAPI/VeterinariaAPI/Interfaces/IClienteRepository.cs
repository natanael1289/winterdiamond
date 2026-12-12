using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Cliente;
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Interfaces;

public interface IClienteRepository
{
    Task<PaginaResultadoDTO<ClienteResponseDTO>> BuscarAsync(
        string? nombre,
        string? documento,
        string? telefono,
        string? mail,
        int pagina,
        int tamano);

    Task<List<ClienteResponseDTO>> GetAll();
    Task<ClienteResponseDTO?> GetById(int id);
    Task<ClienteResponseDTO> Create(ClienteCreateDTO dto);
    Task<ClienteResponseDTO> RegisterForUser(
            int userId,
            ClienteCreateDTO dto);
    Task<ClienteResponseDTO?> GetForUser(int userId);
    Task<ClienteResponseDTO?> Update(int id, ClienteUpdateDTO dto);
    Task<bool> Delete(int id);
}
