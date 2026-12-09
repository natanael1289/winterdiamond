
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.DetalleCarrito;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DetalleCarritoController : ControllerBase
    {
        private readonly DetalleCarritoService _service;

        public DetalleCarritoController(DetalleCarritoService service)
        {
            _service = service;
        }

        // Ver todos los detalles de carritos
        [HttpGet]
        [Authorize(Roles = "Recepcionista,Administrador")]
        public async Task<ActionResult<List<DetalleCarritoResponseDTO>>> GetAll()
        {
            var detalles = await _service.GetAll();
            return Ok(detalles);
        }

        // Ver un detalle específico
        [HttpGet("{id}")]
        [Authorize(Roles = "Recepcionista,Administrador")]
        public async Task<ActionResult<DetalleCarritoResponseDTO>> GetById(int id)
        {
            var detalle = await _service.GetById(id);

            if (detalle == null)
                return NotFound("No se encontró el detalle del carrito.");

            return Ok(detalle);
        }

        // Crear un detalle
        [HttpPost]
        [Authorize(Roles = "Recepcionista,Administrador")]
        public async Task<ActionResult<DetalleCarritoResponseDTO>> Create(
            [FromBody] DetalleCarritoCreateDTO dto)
        {
            var detalle = await _service.Create(dto);

            if (detalle == null)
                return BadRequest(
                    "No se pudo agregar el producto. Verifique el carrito, el producto y el stock disponible.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = detalle.IdDetalleCarrito },
                detalle);
        }

        // Actualizar un detalle
        [HttpPut("{id}")]
        [Authorize(Roles = "Recepcionista,Administrador")]
        public async Task<ActionResult<DetalleCarritoResponseDTO>> Update(
            int id,
            [FromBody] DetalleCarritoUpdateDTO dto)
        {
            var detalle = await _service.Update(id, dto);

            if (detalle == null)
                return BadRequest(
                    "No se pudo actualizar el detalle. Verifique los datos y el stock disponible.");

            return Ok(detalle);
        }

        // Eliminar un detalle
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                bool eliminado = await _service.Delete(id);

                if (!eliminado)
                    return NotFound("No se encontró el detalle del carrito.");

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
