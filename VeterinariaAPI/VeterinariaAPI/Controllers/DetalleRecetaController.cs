using Microsoft.AspNetCore.Authorization; // <-- Necesario para [Authorize]
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.DetalleReceta;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Exige que cualquier petición tenga un token JWT válido por defecto
    public class DetalleRecetaController : ControllerBase
    {
        private readonly DetalleRecetaService _service;

        public DetalleRecetaController(DetalleRecetaService service)
        {
            _service = service;
        }

        // Ver todos los detalles de receta: Veterinarios, Administradores y Recepcionistas
        [HttpGet]
        [Authorize(Roles = "Veterinario, Administrador, Recepcionista")]
        public ActionResult<List<DetalleRecetaResponseDTO>> GetAll()
        {
            return Ok(_service.GetAll());
        }

        // Ver un detalle de receta por ID
        [HttpGet("{id}")]
        [Authorize(Roles = "Veterinario, Administrador, Recepcionista")]
        public ActionResult<DetalleRecetaResponseDTO> GetById(int id)
        {
            var detalle = _service.GetById(id);

            if (detalle == null)
                return NotFound(new { mensaje = "Detalle de receta no encontrado." });

            return Ok(detalle);
        }

        // Crear un detalle de receta: Exclusivo para Veterinarios y Administradores
        [HttpPost]
        [Authorize(Roles = "Veterinario, Administrador")]
        public ActionResult<DetalleRecetaResponseDTO> Create(
            [FromBody] DetalleRecetaCreateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            if (!_service.ReferenciasValidas(dto.IdProducto))
            {
                return BadRequest(new
                {
                    mensaje = "La receta o el producto no existen."
                });
            }

            var detalle = _service.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = detalle.IdDetalleReceta },
                detalle
            );
        }

        // Actualizar un detalle de receta: Exclusivo para Veterinarios y Administradores
        [HttpPut("{id}")]
        [Authorize(Roles = "Veterinario, Administrador")]
        public ActionResult<DetalleRecetaResponseDTO> Update(
    int id, [FromBody] DetalleRecetaUpdateDTO dto)
        {
            if (_service.GetById(id) == null)
                return NotFound(new
                {
                    mensaje = "Detalle de receta no encontrado."
                });

            if (!_service.ReferenciasValidas(dto.IdProducto))
            {
                return BadRequest(new
                {
                    mensaje = "El producto no existe."
                });
            }

            var detalle = _service.Update(id, dto);

            return Ok(detalle);
        }

        // Eliminar un detalle de receta: Reservado estrictamente para el Administrador
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public IActionResult Delete(int id)
        {
            if (_service.GetById(id) == null)
                return NotFound(new { mensaje = "Detalle de receta no encontrado." });

            try
            {
                _service.Delete(id);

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