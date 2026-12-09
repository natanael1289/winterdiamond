using VeterinariaAPI.DTOs.Producto;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Services
{
    public class ProductoService
    {
        private readonly ProductoRepository _repository;

        public ProductoService(ProductoRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ProductoResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<ProductoResponseDTO?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<List<ProductoInventarioDTO>> GetInventario()
        {
            return await _repository.GetInventario();
        }

        public async Task<ProductoResponseDTO?> Create(
            ProductoCreateDTO dto)
        {
            return await _repository.Create(dto);
        }

        public async Task<ProductoResponseDTO?> Update(
            int id, ProductoUpdateDTO dto)
        {
            return await _repository.Update(id, dto);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }

        public async Task<bool> UpdateImage(
    int id,
    string imageUrl,
    string imageKey)
        {
            return await _repository.UpdateImage(
                id, imageUrl, imageKey);
        }
    }
}