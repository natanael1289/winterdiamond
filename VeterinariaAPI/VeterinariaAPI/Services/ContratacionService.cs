using VeterinariaAPI.DTOs.Contratacion;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Services
{
    public class ContratacionService
    {
        private readonly ContratacionRepository _repository;

        public ContratacionService(ContratacionRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ContratacionResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<ContratacionResponseDTO?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<List<ContratacionResponseDTO>> GetByEmpleado(int idEmpleado)
        {
            return await _repository.GetByEmpleado(idEmpleado);
        }

        public async Task<ContratacionResponseDTO?> Create(
            ContratacionCreateDTO dto)
        {
            return await _repository.Create(dto);
        }

        public async Task<ContratacionResponseDTO?> Update(
            int id,
            ContratacionUpdateDTO dto)
        {
            return await _repository.Update(id, dto);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }
    }
}