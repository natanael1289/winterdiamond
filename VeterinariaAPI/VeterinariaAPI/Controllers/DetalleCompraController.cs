using Microsoft.AspNetCore.Authorization; // <-- Necesario para [Authorize]
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.DetalleCompra;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Exige que cualquier petición tenga un token JWT válido por defecto
    public class DetalleCompraController : ControllerBase
    {
        private readonly DetalleCompraService _service;

        public DetalleCompraController(DetalleCompraService service)
        {
            _service = service;
        }

        // Ver todos los detalles de compra: Tarea interna para Recepcionistas y Administradores
        [HttpGet]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<List<DetalleCompraResponseDTO>>> GetAll()
        {
            var detalles = await _service.GetAll();
            return Ok(detalles);
        }

        // Ver un detalle de compra específico por ID
        [HttpGet("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<DetalleCompraResponseDTO>> GetById(int id)
        {
            var detalle = await _service.GetById(id);

            if (detalle == null)
                return NotFound("No se encontró el detalle de compra.");

            return Ok(detalle);
        }

        // Registrar un producto dentro de una compra: Permitido para Recepcionistas y Administradores
        [HttpPost]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<DetalleCompraResponseDTO>> Create(
            [FromBody] DetalleCompraCreateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var detalle = await _service.Create(dto);

            if (detalle == null)
                return BadRequest("La compra o el producto no existen.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = detalle.IdDetalleCompra },
                detalle);
        }

        // Actualizar un detalle de compra: Exclusivo para Recepcionistas y Administradores
        [HttpPut("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<DetalleCompraResponseDTO>> Update(
            int id, [FromBody] DetalleCompraUpdateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var detalle = await _service.Update(id, dto);

            if (detalle == null)
                return BadRequest(
                    "No se encontró el detalle, la compra o el producto.");

            return Ok(detalle);
        }

        // Eliminar un detalle de compra: Reservado estrictamente para el Administrador por control financiero e inventario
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