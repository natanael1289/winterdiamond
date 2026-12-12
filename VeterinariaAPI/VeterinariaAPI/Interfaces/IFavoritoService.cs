using VeterinariaAPI.DTOs.Favorito;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Interfaces;

public interface IFavoritoService
{
    Task<List<FavoritoResponseDTO>> GetAll();
    Task<List<FavoritoResponseDTO>> GetByCliente(int idCliente);
    Task<FavoritoResponseDTO?> GetById(int id);
    Task<FavoritoResponseDTO?> Create(
            FavoritoCreateDTO dto);
    Task<FavoritoResponseDTO?> CreateForCliente(
            int idCliente, int idProducto);
    Task<FavoritoResponseDTO?> Update(
            int id, FavoritoUpdateDTO dto);
    Task<bool> Delete(int id);
    Task<bool> DeleteByCliente(int idCliente, int idProducto);
}
