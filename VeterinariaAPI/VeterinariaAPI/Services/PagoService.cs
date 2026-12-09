using System.Text.Json;
using VeterinariaAPI.DTOs.Pago;
using VeterinariaAPI.Models;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Services
{
    public class PagoService
    {
        private readonly PagoRepository _repository;
        private readonly MercadoPagoService _mercadoPago;
        private readonly ILogger<PagoService> _logger;

        public PagoService(
            PagoRepository repository,
            MercadoPagoService mercadoPago,
            ILogger<PagoService> logger)
        {
            _repository = repository;
            _mercadoPago = mercadoPago;
            _logger = logger;
        }
        // Crear un pago con todos los productos del carrito.
        public async Task<PagoCreacionResponseDTO> CrearPagoCarritoAsync(
            int idCliente)
        {
            return await CrearPagoAsync(idCliente, "CARRITO");
        }


        // Crear un pago directo de un producto,
        // sin modificar el carrito del cliente.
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


        // Método privado reutilizable para ambas modalidades de compra.
        private async Task<PagoCreacionResponseDTO> CrearPagoAsync(
            int idCliente,
            string origen,
            int idProducto = 0,
            int cantidad = 0)
        {
            // Bloquear la compra directa hasta completar el repositorio.
            if (origen == "COMPRA_DIRECTA")
            {
                throw new InvalidOperationException(
                    "La compra directa todavía no está disponible.");
            }

            // Obtener los productos del carrito.
            var snapshot = await _repository
                .ObtenerCarritoSnapshotAsync(idCliente);

            // Validar que existan productos para pagar.
            if (snapshot == null)
            {
                throw new InvalidOperationException(
                    origen == "COMPRA_DIRECTA"
                        ? "El producto no está disponible para comprar."
                        : "Tu carrito está vacío. Agregá productos antes de pagar.");
            }

            // Validar el importe de la operación.
            if (snapshot.Total <= 0)
            {
                throw new InvalidOperationException(
                    "El importe de la compra debe ser mayor a cero.");
            }

            // Crear el registro de pago pendiente.
            var pago = new Pago
            {
                IdCliente = idCliente,

                // Identificar si corresponde al carrito
                // o a una compra directa.
                Origen = origen,

                Referencia = $"pago-{Guid.NewGuid():N}",
                IdempotencyKey = Guid.NewGuid().ToString(),
                Monto = snapshot.Total,
                Moneda = _mercadoPago.Moneda,
                Estado = "PENDIENTE",

                // Guardar los productos correspondientes a esta compra.
                ItemsJson = JsonSerializer.Serialize(snapshot.Items),

                FechaCreacion = DateTime.Now
            };

            await _repository.CrearAsync(pago);

            try
            {
                // Crear la orden en Mercado Pago.
                var orden = await _mercadoPago.CrearOrdenAsync(
                    pago.IdPago,
                    pago.Referencia,
                    pago.IdempotencyKey,
                    pago.Monto,
                    snapshot.Items,
                    snapshot.Email);

                // Actualizar la información del pago.
                pago.MercadoPagoOrderId = orden.OrderId;
                pago.EstadoMercadoPago = orden.Estado;
                pago.FechaActualizacion = DateTime.Now;

                await _repository.GuardarAsync(pago);

                // Devolver la URL para realizar el pago.
                return new PagoCreacionResponseDTO
                {
                    PagoId = pago.IdPago,
                    Url = orden.CheckoutUrl
                };
            }
            catch (Exception ex)
            {
                // Registrar el error de la operación.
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
        //public async Task<PagoCreacionResponseDTO> CrearPagoCarritoAsync(
        //    int idCliente)

        //{


        //    var snapshot = await _repository
        //        .ObtenerCarritoSnapshotAsync(idCliente);

        //    if (snapshot == null)
        //    {
        //        throw new InvalidOperationException(
        //            "Tu carrito está vacío. Agregá productos antes de pagar.");
        //    }

        //    var pago = new Pago
        //    {
        //        IdCliente = idCliente,
        //        Origen = "CARRITO",
        //        Referencia = $"pago-{Guid.NewGuid():N}",
        //        IdempotencyKey = Guid.NewGuid().ToString(),
        //        Monto = snapshot.Total,
        //        Moneda = _mercadoPago.Moneda,
        //        Estado = "PENDIENTE",
        //        ItemsJson = JsonSerializer.Serialize(snapshot.Items),
        //        FechaCreacion = DateTime.Now
        //    };

        //    await _repository.CrearAsync(pago);

        //    try
        //    {
        //        var orden = await _mercadoPago.CrearOrdenAsync(
        //            pago.IdPago,
        //            pago.Referencia,
        //            pago.IdempotencyKey,
        //            pago.Monto,
        //            snapshot.Items,
        //            snapshot.Email);

        //        pago.MercadoPagoOrderId = orden.OrderId;
        //        pago.EstadoMercadoPago = orden.Estado;
        //        pago.FechaActualizacion = DateTime.Now;

        //        await _repository.GuardarAsync(pago);

        //        return new PagoCreacionResponseDTO
        //        {
        //            PagoId = pago.IdPago,
        //            Url = orden.CheckoutUrl
        //        };
        //    }
        //    catch (Exception ex)
        //    {
        //        pago.Estado = "ERROR";
        //        pago.EstadoDetalle = Truncar(ex.Message, 250);
        //        pago.FechaActualizacion = DateTime.Now;

        //        await _repository.GuardarAsync(pago);

        //        _logger.LogError(
        //            ex,
        //            "Error al crear la orden de Mercado Pago para el pago {PagoId}.",
        //            pago.IdPago);

        //        throw;
        //    }
        //}

        public async Task<PagoResponseDTO> SincronizarPagoAsync(
            int pagoId,
            int? idCliente,
            bool esAdministrativo)
        {
            var pago = await _repository.GetByIdAsync(pagoId);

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
