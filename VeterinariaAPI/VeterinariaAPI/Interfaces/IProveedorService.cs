using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Proveedor;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Interfaces;

public interface IProveedorService
{
    Task<PaginaResultadoDTO<ProveedorResponseDTO>> BuscarAsync(
        string? nombre,
        string? telefono,
        string? mail,
        int pagina,
        int tamano);

    Task<List<ProveedorResponseDTO>> GetAll();
    Task<ProveedorResponseDTO?> GetById(int id);
    Task<ProveedorResponseDTO> Create(
            ProveedorCreateDTO dto);
    Task<ProveedorResponseDTO?> Update(
            int id, ProveedorUpdateDTO dto);
    Task<bool> Delete(int id);
}
