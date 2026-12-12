using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.DetalleVenta;
using VeterinariaAPI.Services;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DetalleVentaController : ControllerBase
    {
        private readonly IDetalleVentaService _service;

        public DetalleVentaController(IDetalleVentaService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<List<DetalleVentaResponseDTO>>> GetAll()
        {
            var detalles = await _service.GetAll();
            return Ok(detalles);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<DetalleVentaResponseDTO>> GetById(int id)
        {
            var detalle = await _service.GetById(id);

            if (detalle == null)
                return NotFound("No se encontró el detalle de venta.");

            return Ok(detalle);
        }

        [HttpPost]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<DetalleVentaResponseDTO>> Create(
            [FromBody] DetalleVentaCreateDTO dto)
        {
            var detalle = await _service.Create(dto);

            if (detalle == null)
                return BadRequest("La venta o el producto no existen.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = detalle.IdDetalleVenta },
                detalle);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<DetalleVentaResponseDTO>> Update(
            int id, [FromBody] DetalleVentaUpdateDTO dto)
        {
            var detalle = await _service.Update(id, dto);

            if (detalle == null)
                return BadRequest(
                    "No se encontró el detalle, la venta o el producto.");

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
                    return NotFound("No se encontró el detalle de venta.");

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
