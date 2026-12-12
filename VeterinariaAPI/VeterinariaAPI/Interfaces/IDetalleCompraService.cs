using VeterinariaAPI.DTOs.DetalleCompra;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Interfaces;

public interface IDetalleCompraService
{
    Task<List<DetalleCompraResponseDTO>> GetAll();
    Task<DetalleCompraResponseDTO?> GetById(int id);
    Task<DetalleCompraResponseDTO?> Create(
            DetalleCompraCreateDTO dto);
    Task<DetalleCompraResponseDTO?> Update(
            int id, DetalleCompraUpdateDTO dto);
    Task<bool> Delete(int id);
}
