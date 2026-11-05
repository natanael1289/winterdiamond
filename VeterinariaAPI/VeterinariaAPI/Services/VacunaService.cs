using VeterinariaAPI.DTOs.Vacuna;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Services
{
    public class VacunaService
    {
        private readonly VacunaRepository _repository;

        public VacunaService(VacunaRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<VacunaResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<VacunaResponseDTO?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<VacunaResponseDTO> Create(
            VacunaCreateDTO dto)
        {
            return await _repository.Create(dto);
        }

        public async Task<VacunaResponseDTO?> Update(
            int id,
            VacunaUpdateDTO dto)
        {
            return await _repository.Update(id, dto);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }
    }
}