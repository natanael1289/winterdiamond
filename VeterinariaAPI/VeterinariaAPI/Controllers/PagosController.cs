using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;
using VeterinariaAPI.DTOs.Pago;
using VeterinariaAPI.Services;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PagosController : ControllerBase
    {
        private readonly IPagoService _service;
        private readonly IMercadoPagoService _mercadoPago;
        private readonly ILogger<PagosController> _logger;

        public PagosController(
            IPagoService service,
            IMercadoPagoService mercadoPago,
            ILogger<PagosController> logger)
        {
            _service = service;
            _mercadoPago = mercadoPago;
            _logger = logger;
        }

        [HttpPost("carrito")]
        [Authorize(Roles = "Cliente")]
        public async Task<ActionResult<PagoCreacionResponseDTO>>
            CrearPagoCarrito()
        {
            var claim = User.FindFirstValue("IdCliente");

            if (!int.TryParse(claim, out int idCliente))
            {
                return Unauthorized(
                    "La cuenta no está vinculada a un cliente.");
            }

            try
            {
                var pago = await _service.CrearPagoCarritoAsync(idCliente);
                return Ok(pago);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (MercadoPagoException ex)
            {
                return StatusCode(502, ex.Message);
            }
        }

        [HttpPost("directo")]
        [Authorize(Roles = "Cliente")]
        public async Task<ActionResult<PagoCreacionResponseDTO>>
            CrearPagoDirecto([FromBody] PagoDirectoCreateDTO dto)
        {
            var claim = User.FindFirstValue("IdCliente");

            if (!int.TryParse(claim, out int idCliente))
            {
                return Unauthorized(
                    "La cuenta no está vinculada a un cliente.");
            }

            try
            {
                var pago = await _service.CrearPagoDirectoAsync(
                    idCliente, dto.IdProducto, dto.Cantidad);

                return Ok(pago);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (MercadoPagoException ex)
            {
                return StatusCode(502, ex.Message);
            }
        }

        [HttpGet("mios")]
        [Authorize(Roles = "Cliente")]
        public async Task<ActionResult<List<PagoResponseDTO>>> GetMisPagos()
        {
            var claim = User.FindFirstValue("IdCliente");

            if (!int.TryParse(claim, out int idCliente))
            {
                return Unauthorized(
                    "La cuenta no está vinculada a un cliente.");
            }

            return Ok(await _service.GetMisPagosAsync(idCliente));
        }

        [HttpPost("{id:int}/sincronizar")]
        [Authorize]
        public async Task<ActionResult<PagoResponseDTO>> Sincronizar(int id)
        {
            var claim = User.FindFirstValue("IdCliente");

            int? idCliente = int.TryParse(claim, out int clienteId)
                ? clienteId
                : null;

            bool esAdministrativo =
                User.IsInRole("Administrador")
                || User.IsInRole("Recepcionista");

            if (!esAdministrativo && !idCliente.HasValue)
                return Forbid();

            try
            {
                var pago = await _service.SincronizarPagoAsync(
                    id, idCliente, esAdministrativo);

                return Ok(pago);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (MercadoPagoException ex)
            {
                return StatusCode(502, ex.Message);
            }
        }

        [HttpPost("referencia/{referencia}/sincronizar")]
        [Authorize]
        public async Task<ActionResult<PagoResponseDTO>>
            SincronizarPorReferencia(string referencia)
        {
            var claim = User.FindFirstValue("IdCliente");

            int? idCliente = int.TryParse(claim, out int clienteId)
                ? clienteId
                : null;

            bool esAdministrativo =
                User.IsInRole("Administrador")
                || User.IsInRole("Recepcionista");

            if (!esAdministrativo && !idCliente.HasValue)
                return Forbid();

            try
            {
                var pago = await _service
                    .SincronizarPagoPorReferenciaAsync(
                        referencia, idCliente, esAdministrativo);

                return Ok(pago);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (MercadoPagoException ex)
            {
                return StatusCode(502, ex.Message);
            }
        }

        [HttpGet]
        [Authorize(Roles = "Administrador, Recepcionista")]
        public async Task<ActionResult<List<PagoResponseDTO>>> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpPost("webhook")]
        [AllowAnonymous]
        public async Task<IActionResult> Webhook(
            [FromQuery(Name = "data.id")] string? dataId,
            [FromQuery] string? type)
        {
            var xSignature = Request.Headers["x-signature"].ToString();
            var xRequestId = Request.Headers["x-request-id"].ToString();

            if (!_mercadoPago.ValidarFirmaWebhook(
                xSignature, xRequestId, dataId))
            {
                _logger.LogWarning(
                    "Webhook de Mercado Pago con firma inválida.");
                return Unauthorized();
            }

            if (string.IsNullOrWhiteSpace(dataId))
            {
                try
                {
                    using var json = await JsonDocument.ParseAsync(Request.Body);

                    if (json.RootElement.TryGetProperty("data", out var data)
                        && data.TryGetProperty("id", out var id))
                    {
                        dataId = id.ValueKind == JsonValueKind.String
                            ? id.GetString()
                            : id.ToString();
                    }
                }
                catch (JsonException)
                {
                }
            }

            if (string.IsNullOrWhiteSpace(dataId))
                return Ok();

            try
            {
                await _service.ProcesarWebhookAsync(dataId);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al procesar el webhook de la orden {OrderId}.",
                    dataId);

                return StatusCode(500);
            }
        }
    }
}
