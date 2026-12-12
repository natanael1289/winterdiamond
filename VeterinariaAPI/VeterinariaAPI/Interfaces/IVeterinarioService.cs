using VeterinariaAPI.DTOs.Veterinario;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Interfaces;

public interface IVeterinarioService
{
    Task<List<VeterinarioResponseDTO>> GetAll();
    Task<VeterinarioResponseDTO?> GetById(int id);
    Task<VeterinarioResponseDTO?> Create(VeterinarioCreateDTO dto);
    Task<VeterinarioResponseDTO?> Update(
            int id,
            VeterinarioUpdateDTO dto);
    Task<bool> Delete(int id);
}
