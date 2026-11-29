using VeterinariaAPI.DTOs.Venta;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Services
{
    public class VentaService
    {
        private readonly VentaRepository _repository;

        public VentaService(VentaRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<VentaResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<VentaResponseDTO?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        //public async Task<VentaResponseDTO?> Create(VentaCreateDTO dto)
        //{
        //    return await _repository.Create(dto);
        //}

        //public async Task<VentaResponseDTO?> Update(
        //    int id, VentaUpdateDTO dto)
        //{
        //    return await _repository.Update(id, dto);
        //}

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }

        public async Task<VentaResponseDTO> Comprar(int idCliente)
        {
            return await _repository.Comprar(idCliente);
        }
    }
}