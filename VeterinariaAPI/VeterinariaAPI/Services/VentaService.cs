using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Venta;
using VeterinariaAPI.Repositories;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Services
{
    public class VentaService : IVentaService
    {
        private readonly IVentaRepository _repository;

        public VentaService(IVentaRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<VentaResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<PaginaResultadoDTO<VentaResponseDTO>> BuscarAsync(
            string? cliente,
            DateTime? fechaDesde,
            DateTime? fechaHasta,
            int pagina,
            int tamano)
        {
            ValidacionFiltros.Validar(pagina, tamano);

            return await _repository.BuscarAsync(
                cliente?.Trim(),
                fechaDesde,
                fechaHasta,
                pagina,
                tamano);
        }

        public async Task<VentaResponseDTO?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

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
