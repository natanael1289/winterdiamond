using VeterinariaAPI.DTOs.CategoriaProducto;
using VeterinariaAPI.Repositories;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Services
{
    public class CategoriaProductoService : ICategoriaProductoService
    {
        private readonly ICategoriaProductoRepository _repository;

        public CategoriaProductoService(
            ICategoriaProductoRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<CategoriaProductoResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<CategoriaProductoResponseDTO?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<CategoriaProductoResponseDTO> Create(
            CategoriaProductoCreateDTO dto)
        {
            return await _repository.Create(dto);
        }

        public async Task<CategoriaProductoResponseDTO?> Update(
            int id, CategoriaProductoUpdateDTO dto)
        {
            return await _repository.Update(id, dto);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }
    }
}
