
using Microsoft.AspNetCore.Authorization; // <-- Necesario para [Authorize]
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.Receta;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Exige que cualquier petición tenga un token JWT válido por defecto
    public class RecetaController : ControllerBase
    {
        private readonly RecetaService _service;

        public RecetaController(RecetaService service)
        {
            _service = service;
        }

        // Ver todas las recetas: Veterinarios, Administradores y Recepcionistas
        [HttpGet]
        [Authorize(Roles = "Veterinario, Administrador, Recepcionista")]
        public ActionResult<List<RecetaResponseDTO>> GetAll()
        {
            return Ok(_service.GetAll());
        }

        // Ver una receta por ID
        [HttpGet("{id}")]
        [Authorize(Roles = "Veterinario, Administrador, Recepcionista")]
        public ActionResult<RecetaResponseDTO> GetById(int id)
        {
            var receta = _service.GetById(id);

            if (receta == null)
                return NotFound(new { mensaje = "Receta no encontrada." });

            return Ok(receta);
        }

        // Crear una receta: Tarea exclusiva del Veterinario o Administrador
        [HttpPost]
        [Authorize(Roles = "Veterinario, Administrador")]
        public ActionResult<RecetaResponseDTO> Create([FromBody] RecetaCreateDTO dto)
        {
            if (!_service.ConsultaDisponible(dto.IdConsulta))
            {
                return BadRequest(new
                {
                    mensaje = "La consulta no existe o ya tiene una receta."
                });
            }

            var receta = _service.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = receta.IdReceta },
                receta
            );
        }

        // Actualizar una receta: Exclusivo para Veterinarios y Administradores
        [HttpPut("{id}")]
        [Authorize(Roles = "Veterinario, Administrador")]
        public ActionResult<RecetaResponseDTO> Update(
            int id, [FromBody] RecetaUpdateDTO dto)
        {
            if (_service.GetById(id) == null)
                return NotFound(new { mensaje = "Receta no encontrada." });

            if (!_service.ConsultaDisponible(dto.IdConsulta, id))
            {
                return BadRequest(new
                {
                    mensaje = "La consulta no existe o ya tiene otra receta."
                });
            }

            var receta = _service.Update(id, dto);

            return Ok(receta);
        }

        // Eliminar una receta: Generalmente reservado solo para el Administrador
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public IActionResult Delete(int id)
        {
            if (_service.GetById(id) == null)
                return NotFound(new { mensaje = "Receta no encontrada." });

            if (_service.TieneDetalles(id))
            {
                return Conflict(new
                {
                    mensaje = "Este dato no se puede borrar porque tiene registros asociados."
                });
            }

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