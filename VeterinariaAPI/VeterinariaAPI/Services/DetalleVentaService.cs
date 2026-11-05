using VeterinariaAPI.DTOs.DetalleVenta;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Services
{
    public class DetalleVentaService
    {
        private readonly DetalleVentaRepository _repository;

        public DetalleVentaService(DetalleVentaRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<DetalleVentaResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<DetalleVentaResponseDTO?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<DetalleVentaResponseDTO?> Create(
            DetalleVentaCreateDTO dto)
        {
            return await _repository.Create(dto);
        }

        public async Task<DetalleVentaResponseDTO?> Update(
            int id, DetalleVentaUpdateDTO dto)
        {
            return await _repository.Update(id, dto);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }
    }
}