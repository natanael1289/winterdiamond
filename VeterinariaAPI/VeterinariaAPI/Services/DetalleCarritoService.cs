using VeterinariaAPI.DTOs.DetalleCarrito;
using VeterinariaAPI.Repositories;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Services
{
    public class DetalleCarritoService : IDetalleCarritoService
    {
        private readonly IDetalleCarritoRepository _repository;

        public DetalleCarritoService(IDetalleCarritoRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<DetalleCarritoResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<DetalleCarritoResponseDTO?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<DetalleCarritoResponseDTO?> Create(
            DetalleCarritoCreateDTO dto)
        {
            return await _repository.Create(dto);
        }

        public async Task<DetalleCarritoResponseDTO?> Update(
            int id, DetalleCarritoUpdateDTO dto)
        {
            return await _repository.Update(id, dto);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }

        public Task<DetalleCarritoResponseDTO?> AgregarProductoCliente(
    int idCarrito, DetalleCarritoClienteCreateDTO dto)
        {
            return _repository.AgregarProductoCliente(idCarrito, dto);
        }

        public Task<DetalleCarritoResponseDTO?> ActualizarCantidadCliente(
            int idCliente, int idProducto, int cantidad)
        {
            return _repository.ActualizarCantidadCliente(
                idCliente, idProducto, cantidad);
        }

        public Task<bool> EliminarProductoCliente(
            int idCliente, int idProducto)
        {
            return _repository.EliminarProductoCliente(
                idCliente, idProducto);
        }
    }
}
