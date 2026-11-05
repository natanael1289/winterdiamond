using VeterinariaAPI.DTOs.Proveedor;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Services
{
    public class ProveedorService
    {
        private readonly ProveedorRepository _repository;

        public ProveedorService(ProveedorRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ProveedorResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<ProveedorResponseDTO?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<ProveedorResponseDTO> Create(
            ProveedorCreateDTO dto)
        {
            return await _repository.Create(dto);
        }

        public async Task<ProveedorResponseDTO?> Update(
            int id, ProveedorUpdateDTO dto)
        {
            return await _repository.Update(id, dto);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }
    }
}