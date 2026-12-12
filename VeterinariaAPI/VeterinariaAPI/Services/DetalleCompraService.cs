using VeterinariaAPI.DTOs.DetalleCompra;
using VeterinariaAPI.Repositories;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Services
{
    public class DetalleCompraService : IDetalleCompraService
    {
        private readonly IDetalleCompraRepository _repository;

        public DetalleCompraService(IDetalleCompraRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<DetalleCompraResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<DetalleCompraResponseDTO?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<DetalleCompraResponseDTO?> Create(
            DetalleCompraCreateDTO dto)
        {
            return await _repository.Create(dto);
        }

        public async Task<DetalleCompraResponseDTO?> Update(
            int id, DetalleCompraUpdateDTO dto)
        {
            return await _repository.Update(id, dto);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }
    }
}
