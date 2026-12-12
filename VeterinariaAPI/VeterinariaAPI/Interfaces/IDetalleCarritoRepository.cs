using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.DetalleCarrito;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Interfaces;

public interface IDetalleCarritoRepository
{
    Task<List<DetalleCarritoResponseDTO>> GetAll();
    Task<DetalleCarritoResponseDTO?> GetById(int id);
    Task<DetalleCarritoResponseDTO?> Create(
            DetalleCarritoCreateDTO dto);
    Task<DetalleCarritoResponseDTO?> Update(
            int id, DetalleCarritoUpdateDTO dto);
    Task<bool> Delete(int id);
    Task<DetalleCarritoResponseDTO?> AgregarProductoCliente(
            int idCarrito, DetalleCarritoClienteCreateDTO dto);
    Task<DetalleCarritoResponseDTO?> ActualizarCantidadCliente(
            int idCliente, int idProducto, int cantidad);
    Task<bool> EliminarProductoCliente(
            int idCliente, int idProducto);
}
