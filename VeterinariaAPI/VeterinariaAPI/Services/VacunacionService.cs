using VeterinariaAPI.DTOs.Vacunacion;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Services
{
    public class VacunacionService
    {
        private readonly VacunacionRepository _repository;

        public VacunacionService(VacunacionRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<VacunacionResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<VacunacionResponseDTO?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<VacunacionResponseDTO?> Create(
            VacunacionCreateDTO dto)
        {
            return await _repository.Create(dto);
        }

        public async Task<VacunacionResponseDTO?> Update(
            int id, VacunacionUpdateDTO dto)
        {
            return await _repository.Update(id, dto);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }
    }
}