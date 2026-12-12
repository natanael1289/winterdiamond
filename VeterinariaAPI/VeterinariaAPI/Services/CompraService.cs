using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Compra;
using VeterinariaAPI.Repositories;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Services
{
    public class CompraService : ICompraService
    {
        private readonly ICompraRepository _repository;

        public CompraService(ICompraRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<CompraResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<PaginaResultadoDTO<CompraResponseDTO>> BuscarAsync(
            string? proveedor,
            DateTime? fechaDesde,
            DateTime? fechaHasta,
            int pagina,
            int tamano)
        {
            ValidacionFiltros.Validar(pagina, tamano);

            return await _repository.BuscarAsync(
                proveedor?.Trim(),
                fechaDesde,
                fechaHasta,
                pagina,
                tamano);
        }

        public async Task<CompraResponseDTO?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<CompraResponseDTO?> Create(
            CompraCreateDTO dto)
        {
            return await _repository.Create(dto);
        }

        public async Task<CompraResponseDTO?> CreateReposicion(
            CompraReposicionCreateDTO dto)
        {
            return await _repository.CreateReposicion(dto);
        }

        public async Task<CompraResponseDTO?> Update(
            int id, CompraUpdateDTO dto)
        {
            return await _repository.Update(id, dto);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }
    }
}
