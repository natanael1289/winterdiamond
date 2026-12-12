using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Venta;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Interfaces;

public interface IVentaService
{
    Task<PaginaResultadoDTO<VentaResponseDTO>> BuscarAsync(
        string? cliente,
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        int pagina,
        int tamano);

    Task<List<VentaResponseDTO>> GetAll();
    Task<VentaResponseDTO?> GetById(int id);
    Task<bool> Delete(int id);
    Task<VentaResponseDTO> Comprar(int idCliente);
}
