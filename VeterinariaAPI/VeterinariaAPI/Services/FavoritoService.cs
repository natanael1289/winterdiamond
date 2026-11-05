using VeterinariaAPI.DTOs.Favorito;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Services
{
    public class FavoritoService
    {
        private readonly FavoritoRepository _repository;

        public FavoritoService(FavoritoRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<FavoritoResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<FavoritoResponseDTO?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<FavoritoResponseDTO?> Create(
            FavoritoCreateDTO dto)
        {
            return await _repository.Create(dto);
        }

        public async Task<FavoritoResponseDTO?> Update(
            int id, FavoritoUpdateDTO dto)
        {
            return await _repository.Update(id, dto);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }
    }
}