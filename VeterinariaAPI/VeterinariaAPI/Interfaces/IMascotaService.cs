using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Mascota;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Interfaces;

public interface IMascotaService
{
    Task<PaginaResultadoDTO<MascotaResponseDTO>> BuscarAsync(
        string? nombre,
        string? especie,
        string? raza,
        int? idCliente,
        int pagina,
        int tamano);

    Task<List<MascotaResponseDTO>> GetAll();
    Task<MascotaResponseDTO?> GetById(int id);
    Task<List<MascotaResponseDTO>> GetByCliente(int idCliente);
    Task<MascotaResponseDTO> Create(MascotaCreateDTO dto);
    Task<MascotaResponseDTO?> Update(int id, MascotaUpdateDTO dto);
    Task<bool> UpdateImage(
    int id,
    string imageUrl,
    string imageKey);
    Task<bool> Delete(int id);
    Task<bool> UpdateMyPet(
    int id,
    int idCliente,
    MascotaClienteCreateDTO dto);
}
