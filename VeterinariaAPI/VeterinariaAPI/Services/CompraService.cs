using VeterinariaAPI.DTOs.Compra;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Services
{
    public class CompraService
    {
        private readonly CompraRepository _repository;

        public CompraService(CompraRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<CompraResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<CompraResponseDTO?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<CompraResponseDTO?> Create(
            CompraCreateDTO dto)
        {
            return await _repository.Create(dto);
        }

        public async Task<CompraResponseDTO?> CreateReposicion(
            CompraReposicionCreateDTO dto)
        {
            return await _repository.CreateReposicion(dto);
        }

        public async Task<CompraResponseDTO?> Update(
            int id, CompraUpdateDTO dto)
        {
            return await _repository.Update(id, dto);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }
    }
}