using VeterinariaAPI.DTOs.Pago;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Interfaces;

public interface IMercadoPagoService
{
    string Moneda { get; }

    Task<MercadoPagoOrdenCreada> CrearOrdenAsync(
        string referencia,
        string idempotencyKey,
        decimal monto,
        IEnumerable<PagoItemSnapshotDTO> items,
        string? email);

    Task<MercadoPagoOrdenEstado> ConsultarOrdenAsync(string orderId);

    bool ValidarFirmaWebhook(
        string? xSignature,
        string? xRequestId,
        string? dataId);
}
