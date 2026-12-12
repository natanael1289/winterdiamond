using VeterinariaAPI.DTOs.DetalleCarrito;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Interfaces;

public interface IDetalleCarritoService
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
