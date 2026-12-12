using System.Text.Json;
using VeterinariaAPI.DTOs.Pago;
using VeterinariaAPI.Models;
using VeterinariaAPI.Repositories;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Services
{
    public class PagoService : IPagoService
    {
        private readonly IPagoRepository _repository;
        private readonly IMercadoPagoService _mercadoPago;
        private readonly ILogger<PagoService> _logger;

        public PagoService(
            IPagoRepository repository,
            IMercadoPagoService mercadoPago,
            ILogger<PagoService> logger)
        {
            _repository = repository;
            _mercadoPago = mercadoPago;
            _logger = logger;
        }
        public async Task<PagoCreacionResponseDTO> CrearPagoCarritoAsync(
            int idCliente)
        {
            return await CrearPagoAsync(idCliente, "CARRITO");
        }


        public async Task<PagoCreacionResponseDTO> CrearPagoDirectoAsync(
            int idCliente,
            int idProducto,
            int cantidad)
        {
            if (idProducto <= 0)
            {
                throw new InvalidOperationException(
                    "El producto seleccionado no es válido.");
            }

            if (cantidad <= 0)
            {
                throw new InvalidOperationException(
                    "La cantidad debe ser mayor a cero.");
            }

            return await CrearPagoAsync(
                idCliente,
                "COMPRA_DIRECTA",
                idProducto,
                cantidad);
        }


        private async Task<PagoCreacionResponseDTO> CrearPagoAsync(
            int idCliente,
            string origen,
            int idProducto = 0,
            int cantidad = 0)
        {
            var snapshot = origen == "COMPRA_DIRECTA"
                ? await _repository.ObtenerCompraDirectaSnapshotAsync(
                    idCliente, idProducto, cantidad)
                : await _repository.ObtenerCarritoSnapshotAsync(idCliente);

            if (snapshot == null)
            {
                throw new InvalidOperationException(
                    origen == "COMPRA_DIRECTA"
                        ? "El producto no está disponible para comprar."
                        : "Tu carrito está vacío. Agregá productos antes de pagar.");
            }

            if (snapshot.Total <= 0)
            {
                throw new InvalidOperationException(
                    "El importe de la compra debe ser mayor a cero.");
            }

            var pago = new Pago
            {
                IdCliente = idCliente,

                Origen = origen,

                Referencia = $"pago-{Guid.NewGuid():N}",
                IdempotencyKey = Guid.NewGuid().ToString(),
                Monto = snapshot.Total,
                Moneda = _mercadoPago.Moneda,
                Estado = "PENDIENTE",

                ItemsJson = JsonSerializer.Serialize(snapshot.Items),

                FechaCreacion = DateTime.Now
            };

            await _repository.CrearAsync(pago);

            try
            {
                var orden = await _mercadoPago.CrearOrdenAsync(
                    pago.Referencia,
                    pago.IdempotencyKey,
                    pago.Monto,
                    snapshot.Items,
                    snapshot.Email);

                pago.MercadoPagoOrderId = orden.OrderId;
                pago.EstadoMercadoPago = orden.Estado;
                pago.FechaActualizacion = DateTime.Now;

                await _repository.GuardarAsync(pago);

                return new PagoCreacionResponseDTO
                {
                    PagoId = pago.IdPago,
                    Url = orden.CheckoutUrl
                };
            }
            catch (Exception ex)
            {
                pago.Estado = "ERROR";
                pago.EstadoDetalle = Truncar(ex.Message, 250);
                pago.FechaActualizacion = DateTime.Now;

                await _repository.GuardarAsync(pago);

                _logger.LogError(
                    ex,
                    "Error al crear la orden de Mercado Pago para el pago {PagoId}.",
                    pago.IdPago);

                throw;
            }
        }

        public async Task<PagoResponseDTO> SincronizarPagoAsync(
            int pagoId,
            int? idCliente,
            bool esAdministrativo)
        {
            var pago = await _repository.GetByIdAsync(pagoId);

            return await SincronizarPagoConAsync(
                pago, idCliente, esAdministrativo);
        }

        public async Task<PagoResponseDTO> SincronizarPagoPorReferenciaAsync(
            string referencia,
            int? idCliente,
            bool esAdministrativo)
        {
            if (string.IsNullOrWhiteSpace(referencia))
            {
                throw new KeyNotFoundException("No se encontró el pago.");
            }

            var pago = await _repository.GetByReferenciaAsync(
                referencia.Trim());

            return await SincronizarPagoConAsync(
                pago, idCliente, esAdministrativo);
        }

        private async Task<PagoResponseDTO> SincronizarPagoConAsync(
            Pago? pago,
            int? idCliente,
            bool esAdministrativo)
        {
            if (pago == null)
            {
                throw new KeyNotFoundException("No se encontró el pago.");
            }

            if (!esAdministrativo
                && (!idCliente.HasValue || pago.IdCliente != idCliente.Value))
            {
                throw new UnauthorizedAccessException(
                    "No tenés permiso para consultar este pago.");
            }

            return PagoRepository.Mapear(
                await SincronizarInternoAsync(pago));
        }

        public async Task ProcesarWebhookAsync(string orderId)
        {
            var pago = await _repository.GetByOrderIdAsync(orderId);

            if (pago == null)
            {
                _logger.LogWarning(
                    "Se recibió un webhook de Mercado Pago para una orden " +
                    "desconocida: {OrderId}.",
                    orderId);

                return;
            }

            await SincronizarInternoAsync(pago);
        }

        public async Task<List<PagoResponseDTO>> GetMisPagosAsync(int idCliente)
        {
            var pagos = await _repository.GetByClienteAsync(idCliente);

            return pagos.Select(PagoRepository.Mapear).ToList();
        }

        public async Task<List<PagoResponseDTO>> GetAllAsync()
        {
            var pagos = await _repository.GetAllAsync();

            return pagos.Select(PagoRepository.Mapear).ToList();
        }

        private async Task<Pago> SincronizarInternoAsync(Pago pago)
        {
            if (string.IsNullOrWhiteSpace(pago.MercadoPagoOrderId))
            {
                throw new InvalidOperationException(
                    "El pago no tiene una orden de Mercado Pago asociada.");
            }

            var estado = await _mercadoPago.ConsultarOrdenAsync(
                pago.MercadoPagoOrderId);

            pago.EstadoMercadoPago = estado.Status;
            pago.EstadoDetalle = estado.StatusDetail;
            pago.FechaActualizacion = DateTime.Now;

            var estadoNormalizado = NormalizarEstado(
                estado.Status, estado.StatusDetail);

            if (estadoNormalizado == "PAGADO")
            {
                await _repository.AprobarPagoAsync(
                    pago, estado.Status, estado.StatusDetail);
            }
            else
            {
                pago.Estado = estadoNormalizado;
                await _repository.GuardarAsync(pago);
            }

            return pago;
        }

        private static string NormalizarEstado(
            string? estado,
            string? detalle)
        {
            var status = (estado ?? string.Empty).Trim().ToLowerInvariant();
            var detail = (detalle ?? string.Empty).Trim().ToLowerInvariant();

            if (status == "processed" || status == "approved"
                || detail == "accredited")
            {
                return "PAGADO";
            }

            if (status == "rejected" || status == "failed")
                return "RECHAZADO";

            if (status == "canceled" || status == "cancelled")
                return "CANCELADO";

            if (status == "refunded" || status == "charged_back")
                return "REEMBOLSADO";

            return "PENDIENTE";
        }

        private static string Truncar(string valor, int maximo)
        {
            return valor.Length <= maximo
                ? valor
                : valor[..maximo];
        }
    }
}
