using VeterinariaAPI.DTOs.Consulta;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Services
{
    public class ConsultaService
    {
        private readonly ConsultaRepository _repository;

        public ConsultaService(ConsultaRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ConsultaResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<ConsultaResponseDTO?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<List<ConsultaResponseDTO>> GetByCliente(int idCliente)
        {
            return await _repository.GetByCliente(idCliente);
        }

        public async Task<ConsultaResponseDTO?> Create(
            ConsultaCreateDTO dto)
        {
            return await _repository.Create(dto);
        }

        public async Task<ConsultaResponseDTO?> Update(
            int id,
            ConsultaUpdateDTO dto)
        {
            return await _repository.Update(id, dto);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }
    }
}