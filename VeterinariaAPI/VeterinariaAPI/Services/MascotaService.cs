using VeterinariaAPI.DTOs.Mascota;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Services
{
    public class MascotaService
    {
        private readonly MascotaRepository _repository;

        public MascotaService(MascotaRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<MascotaResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<MascotaResponseDTO?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<List<MascotaResponseDTO>> GetByCliente(int idCliente)
        {
            return await _repository.GetByCliente(idCliente);
        }

        public async Task<MascotaResponseDTO> Create(MascotaCreateDTO dto)
        {
            return await _repository.Create(dto);
        }

        public async Task<MascotaResponseDTO?> Update(int id, MascotaUpdateDTO dto)
        {
            return await _repository.Update(id, dto);
        }

        public async Task<bool> UpdateImage(
    int id,
    string imageUrl,
    string imageKey)
        {
            return await _repository.UpdateImage(
                id, imageUrl, imageKey);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }

        public async Task<bool> UpdateMyPet(
    int id,
    int idCliente,
    MascotaClienteCreateDTO dto)
        {
            return await _repository.UpdateMyPet(
                id,
                idCliente,
                dto);
        }
    }
}
