using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.DetalleReceta;
using VeterinariaAPI.Services;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DetalleRecetaController : ControllerBase
    {
        private readonly IDetalleRecetaService _service;

        public DetalleRecetaController(IDetalleRecetaService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Veterinario, Administrador, Recepcionista")]
        public ActionResult<List<DetalleRecetaResponseDTO>> GetAll()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Veterinario, Administrador, Recepcionista")]
        public ActionResult<DetalleRecetaResponseDTO> GetById(int id)
        {
            var detalle = _service.GetById(id);

            if (detalle == null)
                return NotFound(new { mensaje = "Detalle de receta no encontrado." });

            return Ok(detalle);
        }

        [HttpPost]
        [Authorize(Roles = "Veterinario, Administrador")]
        public ActionResult<DetalleRecetaResponseDTO> Create(
            [FromBody] DetalleRecetaCreateDTO dto)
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
