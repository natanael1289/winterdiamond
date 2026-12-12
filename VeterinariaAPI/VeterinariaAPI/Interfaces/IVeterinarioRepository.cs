using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Veterinario;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Interfaces;

public interface IVeterinarioRepository
{
    Task<List<VeterinarioResponseDTO>> GetAll();
    Task<VeterinarioResponseDTO?> GetById(int id);
    Task<VeterinarioResponseDTO?> Create(VeterinarioCreateDTO dto);
    Task<VeterinarioResponseDTO?> Update(
            int id,
            VeterinarioUpdateDTO dto);
    Task<bool> Delete(int id);
}
