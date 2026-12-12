using VeterinariaAPI.DTOs.Cliente;
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.Repositories;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _repository;

        public ClienteService(IClienteRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ClienteResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<PaginaResultadoDTO<ClienteResponseDTO>> BuscarAsync(
            string? nombre,
            string? documento,
            string? telefono,
            string? mail,
            int pagina,
            int tamano)
        {
            ValidacionFiltros.Validar(pagina, tamano);

            return await _repository.BuscarAsync(
                nombre?.Trim(),
                documento?.Trim(),
                telefono?.Trim(),
                mail?.Trim(),
                pagina,
                tamano);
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
