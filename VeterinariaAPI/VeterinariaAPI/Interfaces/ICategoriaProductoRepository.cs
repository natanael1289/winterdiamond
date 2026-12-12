using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.CategoriaProducto;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Interfaces;

public interface ICategoriaProductoRepository
{
    Task<List<CategoriaProductoResponseDTO>> GetAll();
    Task<CategoriaProductoResponseDTO?> GetById(int id);
    Task<CategoriaProductoResponseDTO> Create(
            CategoriaProductoCreateDTO dto);
    Task<CategoriaProductoResponseDTO?> Update(
            int id, CategoriaProductoUpdateDTO dto);
    Task<bool> Delete(int id);
}
