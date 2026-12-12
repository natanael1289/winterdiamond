using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.DetalleVenta;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Interfaces;

public interface IDetalleVentaRepository
{
    Task<List<DetalleVentaResponseDTO>> GetAll();
    Task<DetalleVentaResponseDTO?> GetById(int id);
    Task<DetalleVentaResponseDTO?> Create(
            DetalleVentaCreateDTO dto);
    Task<DetalleVentaResponseDTO?> Update(
            int id, DetalleVentaUpdateDTO dto);
    Task<bool> Delete(int id);
}
