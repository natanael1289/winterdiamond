using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.DetalleCompra;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Interfaces;

public interface IDetalleCompraRepository
{
    Task<List<DetalleCompraResponseDTO>> GetAll();
    Task<DetalleCompraResponseDTO?> GetById(int id);
    Task<DetalleCompraResponseDTO?> Create(
            DetalleCompraCreateDTO dto);
    Task<DetalleCompraResponseDTO?> Update(
            int id, DetalleCompraUpdateDTO dto);
    Task<bool> Delete(int id);
}
