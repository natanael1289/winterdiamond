using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Producto;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Interfaces;

public interface IProductoService
{
    Task<PaginaResultadoDTO<ProductoResponseDTO>> BuscarAsync(
        string? nombre,
        string? categoria,
        int pagina,
        int tamano);

    Task<List<ProductoResponseDTO>> GetAll();
    Task<ProductoResponseDTO?> GetById(int id);
    Task<List<ProductoInventarioDTO>> GetInventario();
    Task<ProductoResponseDTO?> Create(
            ProductoCreateDTO dto);
    Task<ProductoResponseDTO?> Update(
            int id, ProductoUpdateDTO dto);
    Task<bool> Delete(int id);
    Task<bool> UpdateImage(
    int id,
    string imageUrl,
    string imageKey);
}
