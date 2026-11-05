using VeterinariaAPI.DTOs.Veterinario;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Services
{
    public class VeterinarioService
    {
        private readonly VeterinarioRepository _repository;

        public VeterinarioService(VeterinarioRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<VeterinarioResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<VeterinarioResponseDTO?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<VeterinarioResponseDTO?> Create(VeterinarioCreateDTO dto)
        {
            return await _repository.Create(dto);
        }

        public async Task<VeterinarioResponseDTO?> Update(
            int id,
            VeterinarioUpdateDTO dto)
        {
            return await _repository.Update(id, dto);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }
    }
}