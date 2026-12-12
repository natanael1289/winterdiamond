using VeterinariaAPI.DTOs.Veterinario;
using VeterinariaAPI.Repositories;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Services
{
    public class VeterinarioService : IVeterinarioService
    {
        private readonly IVeterinarioRepository _repository;

        public VeterinarioService(IVeterinarioRepository repository)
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
