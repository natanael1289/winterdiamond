using VeterinariaAPI.DTOs.Favorito;
using VeterinariaAPI.Repositories;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Services
{
    public class FavoritoService : IFavoritoService
    {
        private readonly IFavoritoRepository _repository;

        public FavoritoService(IFavoritoRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<FavoritoResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<List<FavoritoResponseDTO>> GetByCliente(int idCliente)
        {
            return await _repository.GetByCliente(idCliente);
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

        public async Task<FavoritoResponseDTO?> CreateForCliente(
            int idCliente, int idProducto)
        {
            return await _repository.CreateForCliente(idCliente, idProducto);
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

        public async Task<bool> DeleteByCliente(int idCliente, int idProducto)
        {
            return await _repository.DeleteByCliente(idCliente, idProducto);
        }
    }
}
