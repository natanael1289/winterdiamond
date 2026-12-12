using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.Venta;
using VeterinariaAPI.Services;
using System.Security.Claims;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VentaController : ControllerBase
    {
        private readonly IVentaService _service;

        public VentaController(IVentaService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<List<VentaResponseDTO>>> GetAll()
        {
            var ventas = await _service.GetAll();
            return Ok(ventas);
        }

        [HttpGet("buscar")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Buscar(
            [FromQuery] string? cliente = null,
            [FromQuery] DateTime? fechaDesde = null,
            [FromQuery] DateTime? fechaHasta = null,
            [FromQuery] int pagina = 1,
            [FromQuery] int tamano = 5)
        {
            try
            {
                var resultado = await _service.BuscarAsync(
                    cliente,
                    fechaDesde,
                    fechaHasta,
                    pagina,
                    tamano);

                return Ok(resultado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<VentaResponseDTO>> GetById(int id)
        {
            var venta = await _service.GetById(id);

            if (venta == null)
                return NotFound("No se encontró la venta.");

            return Ok(venta);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                bool eliminado = await _service.Delete(id);

                if (!eliminado)
                    return NotFound("No se encontró la venta.");

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    mensaje = "Este dato no se puede borrar porque tiene registros asociados."
                });
            }
        }

        [HttpPost("comprar")]
        [Authorize(Roles = "Cliente")]
        public async Task<ActionResult<VentaResponseDTO>> Comprar()
        {
            var idClienteClaim = User.FindFirstValue("IdCliente");

            if (!int.TryParse(idClienteClaim, out int idCliente))
                return Unauthorized("No se pudo identificar al cliente.");

            try
            {
                var venta = await _service.Comprar(idCliente);

                return Ok(venta);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
