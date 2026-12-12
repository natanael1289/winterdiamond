using VeterinariaAPI.DTOs.DetalleVenta;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Interfaces;

public interface IDetalleVentaService
{
    Task<List<DetalleVentaResponseDTO>> GetAll();
    Task<DetalleVentaResponseDTO?> GetById(int id);
    Task<DetalleVentaResponseDTO?> Create(
            DetalleVentaCreateDTO dto);
    Task<DetalleVentaResponseDTO?> Update(
            int id, DetalleVentaUpdateDTO dto);
    Task<bool> Delete(int id);
}
