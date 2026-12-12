using VeterinariaAPI.DTOs.TipoConsulta;
using VeterinariaAPI.Repositories;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Services
{
    public class TipoConsultaService : ITipoConsultaService
    {
        private readonly ITipoConsultaRepository _repository;

        public TipoConsultaService(ITipoConsultaRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<TipoConsultaResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<TipoConsultaResponseDTO?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<TipoConsultaResponseDTO> Create(
            TipoConsultaCreateDTO dto)
        {
            return await _repository.Create(dto);
        }

        public async Task<TipoConsultaResponseDTO?> Update(
            int id,
            TipoConsultaUpdateDTO dto)
        {
            return await _repository.Update(id, dto);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }
    }
}
