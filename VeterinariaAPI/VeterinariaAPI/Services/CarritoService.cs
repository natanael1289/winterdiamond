using VeterinariaAPI.DTOs.Carrito;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Services
{
    public class CarritoService
    {
        private readonly CarritoRepository _repository;

        public CarritoService(CarritoRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<CarritoResponseDTO>> GetAll(string? orden = null)
        {
            return await _repository.GetAll(orden);
        }

        public async Task<CarritoResponseDTO?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<CarritoResponseDTO?> GetByCliente(int idCliente)
        {
            return await _repository.GetByCliente(idCliente);
        }

        public async Task<CarritoResponseDTO?> GetOrCreateByCliente(int idCliente)
        {
            return await _repository.GetOrCreateByCliente(idCliente);
        }

        public async Task<CarritoResponseDTO?> Create(CarritoCreateDTO dto)
        {
            return await _repository.Create(dto);
        }

        public async Task<CarritoResponseDTO?> Update(
            int id, CarritoUpdateDTO dto)
        {
            return await _repository.Update(id, dto);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }
    }
}