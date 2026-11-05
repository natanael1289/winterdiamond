using VeterinariaAPI.DTOs.DetalleCarrito;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Services
{
    public class DetalleCarritoService
    {
        private readonly DetalleCarritoRepository _repository;

        public DetalleCarritoService(DetalleCarritoRepository repository)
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
    }
}