using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Producto;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Interfaces;

public interface IProductoRepository
{
    Task<PaginaResultadoDTO<ProductoResponseDTO>> BuscarAsync(
        string? nombre,
        string? categoria,
        int pagina,
        int tamano);

    Task<List<ProductoResponseDTO>> GetAll();
    Task<ProductoResponseDTO?> GetById(int id);
    Task<ProductoResponseDTO?> Create(
            ProductoCreateDTO dto);
    Task<ProductoResponseDTO?> Update(
            int id, ProductoUpdateDTO dto);
    Task<List<ProductoInventarioDTO>> GetInventario();
    Task<bool> Delete(int id);
    Task<bool> UpdateImage(
    int id,
    string imageUrl,
    string imageKey);
}
