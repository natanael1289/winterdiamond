using Microsoft.AspNetCore.Authorization; // <-- Necesario para [Authorize]
using Microsoft.AspNetCore.Mvc;
using VeterinariaAPI.DTOs.DetalleCarrito;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Exige que cualquier petición tenga un token JWT válido por defecto
    public class DetalleCarritoController : ControllerBase
    {
        private readonly DetalleCarritoService _service;

        public DetalleCarritoController(DetalleCarritoService service)
        {
            _service = service;
        }

        // Ver todos los detalles de carritos: Tarea de supervisión para Recepcionistas y Administradores
        [HttpGet]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<List<DetalleCarritoResponseDTO>>> GetAll()
        {
            var detalles = await _service.GetAll();
            return Ok(detalles);
        }

        // Ver un detalle específico por ID: Accesible para Clientes y Personal autorizado
        [HttpGet("{id}")]
        [Authorize(Roles = "Cliente, Recepcionista, Administrador")]
        public async Task<ActionResult<DetalleCarritoResponseDTO>> GetById(int id)
        {
            var detalle = await _service.GetById(id);

            if (detalle == null)
                return NotFound("No se encontró el detalle del carrito.");

            return Ok(detalle);
        }

        // Agregar un producto al carrito: Permitido para Clientes y Personal
        [HttpPost]
        [Authorize(Roles = "Cliente, Recepcionista, Administrador")]
        public async Task<ActionResult<DetalleCarritoResponseDTO>> Create(
            [FromBody] DetalleCarritoCreateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var detalle = await _service.Create(dto);

            if (detalle == null)
                return BadRequest(
                    "El carrito o el producto no existen, o el producto ya está en ese carrito.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = detalle.IdDetalleCarrito },
                detalle);
        }

        // Actualizar la cantidad o datos de un ítem en el carrito: Permitido para Clientes y Personal
        [HttpPut("{id}")]
        [Authorize(Roles = "Cliente, Recepcionista, Administrador")]
        public async Task<ActionResult<DetalleCarritoResponseDTO>> Update(
            int id, [FromBody] DetalleCarritoUpdateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var detalle = await _service.Update(id, dto);

            if (detalle == null)
                return BadRequest(
                    "No se encontró el detalle, el carrito o el producto, o el producto ya está en ese carrito.");

            return Ok(detalle);
        }

        // Eliminar un producto del carrito: Permitido para Clientes y Personal
        [HttpDelete("{id}")]
        [Authorize(Roles = "Cliente, Recepcionista, Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            bool eliminado = await _service.Delete(id);

            if (!eliminado)
                return NotFound("No se encontró el detalle del carrito.");

            return NoContent();
        }
    }
}