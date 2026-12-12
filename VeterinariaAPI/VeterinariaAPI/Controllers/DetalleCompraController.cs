using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.DetalleCompra;
using VeterinariaAPI.Services;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DetalleCompraController : ControllerBase
    {
        private readonly IDetalleCompraService _service;

        public DetalleCompraController(IDetalleCompraService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<List<DetalleCompraResponseDTO>>> GetAll()
        {
            var detalles = await _service.GetAll();
            return Ok(detalles);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<DetalleCompraResponseDTO>> GetById(int id)
        {
            var detalle = await _service.GetById(id);

            if (detalle == null)
                return NotFound("No se encontró el detalle de compra.");

            return Ok(detalle);
        }

        [HttpPost]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<DetalleCompraResponseDTO>> Create(
            [FromBody] DetalleCompraCreateDTO dto)
        {
            var detalle = await _service.Create(dto);

            if (detalle == null)
                return BadRequest("La compra o el producto no existen.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = detalle.IdDetalleCompra },
                detalle);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<DetalleCompraResponseDTO>> Update(
            int id, [FromBody] DetalleCompraUpdateDTO dto)
        {
            var detalle = await _service.Update(id, dto);

            if (detalle == null)
                return BadRequest(
                    "No se encontró el detalle, la compra o el producto.");

            return Ok(detalle);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                bool eliminado = await _service.Delete(id);

                if (!eliminado)
                    return NotFound("No se encontró el detalle de compra.");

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
    }
}
