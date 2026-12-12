using VeterinariaAPI.DTOs.CategoriaProducto;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Interfaces;

public interface ICategoriaProductoService
{
    Task<List<CategoriaProductoResponseDTO>> GetAll();
    Task<CategoriaProductoResponseDTO?> GetById(int id);
    Task<CategoriaProductoResponseDTO> Create(
            CategoriaProductoCreateDTO dto);
    Task<CategoriaProductoResponseDTO?> Update(
            int id, CategoriaProductoUpdateDTO dto);
    Task<bool> Delete(int id);
}
