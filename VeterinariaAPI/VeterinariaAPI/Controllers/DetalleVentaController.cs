using Microsoft.AspNetCore.Authorization; // <-- Necesario para [Authorize]
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.DetalleVenta;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Exige que cualquier petición tenga un token JWT válido por defecto
    public class DetalleVentaController : ControllerBase
    {
        private readonly DetalleVentaService _service;

        public DetalleVentaController(DetalleVentaService service)
        {
            _service = service;
        }

        // Ver todos los detalles de venta: Tarea interna para Recepcionistas y Administradores
        [HttpGet]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<List<DetalleVentaResponseDTO>>> GetAll()
        {
            var detalles = await _service.GetAll();
            return Ok(detalles);
        }

        // Ver un detalle de venta específico por ID
        [HttpGet("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<DetalleVentaResponseDTO>> GetById(int id)
        {
            var detalle = await _service.GetById(id);

            if (detalle == null)
                return NotFound("No se encontró el detalle de venta.");

            return Ok(detalle);
        }

        // Registrar un producto dentro de una venta: Permitido para Recepcionistas y Administradores
        [HttpPost]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<DetalleVentaResponseDTO>> Create(
            [FromBody] DetalleVentaCreateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var detalle = await _service.Create(dto);

            if (detalle == null)
                return BadRequest("La venta o el producto no existen.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = detalle.IdDetalleVenta },
                detalle);
        }

        // Actualizar un detalle de venta: Exclusivo para Recepcionistas y Administradores
        [HttpPut("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<DetalleVentaResponseDTO>> Update(
            int id, [FromBody] DetalleVentaUpdateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var detalle = await _service.Update(id, dto);

            if (detalle == null)
                return BadRequest(
                    "No se encontró el detalle, la venta o el producto.");

            return Ok(detalle);
        }

        // Eliminar un detalle de venta: Reservado estrictamente para el Administrador por seguridad contable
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