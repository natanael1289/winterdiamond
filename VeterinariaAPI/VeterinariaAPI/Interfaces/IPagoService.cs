using System.Text.Json;
using VeterinariaAPI.DTOs.Pago;
using VeterinariaAPI.Models;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Interfaces;

public interface IPagoService
{
    Task<PagoCreacionResponseDTO> CrearPagoCarritoAsync(
            int idCliente);
    Task<PagoCreacionResponseDTO> CrearPagoDirectoAsync(
            int idCliente,
            int idProducto,
            int cantidad);
    Task<PagoResponseDTO> SincronizarPagoAsync(
            int pagoId,
            int? idCliente,
            bool esAdministrativo);
    Task<PagoResponseDTO> SincronizarPagoPorReferenciaAsync(
            string referencia,
            int? idCliente,
            bool esAdministrativo);
    Task ProcesarWebhookAsync(string orderId);
    Task<List<PagoResponseDTO>> GetMisPagosAsync(int idCliente);
    Task<List<PagoResponseDTO>> GetAllAsync();
}
