using VeterinariaAPI.DTOs.Cliente;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Services
{
    public class ClienteService
    {
        private readonly ClienteRepository _repository;

        public ClienteService(ClienteRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ClienteResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<ClienteResponseDTO?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<ClienteResponseDTO> Create(
            ClienteCreateDTO dto)
        {
            return await _repository.Create(dto);
        }

        public async Task<ClienteResponseDTO> RegisterForUser(
            int userId,
            ClienteCreateDTO dto)
        {
            return await _repository.RegisterForUser(userId, dto);
        }

        public async Task<ClienteResponseDTO?> GetForUser(int userId)
        {
            return await _repository.GetForUser(userId);
        }

        public async Task<ClienteResponseDTO?> Update(
            int id,
            ClienteUpdateDTO dto)
        {
            return await _repository.Update(id, dto);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }
    }
}