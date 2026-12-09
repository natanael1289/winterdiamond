using Microsoft.AspNetCore.Authorization; // <-- Necesario para [Authorize]
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.Vacunacion;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Exige que cualquier petición tenga un token JWT válido por defecto
    public class VacunacionController : ControllerBase
    {
        private readonly VacunacionService _service;

        public VacunacionController(VacunacionService service)
        {
            _service = service;
        }

        // Ver todas las vacunaciones: Veterinarios, Administradores y Recepcionistas
        [HttpGet]
        [Authorize(Roles = "Veterinario, Administrador, Recepcionista")]
        public async Task<IActionResult> GetAll()
        {
            var vacunaciones = await _service.GetAll();
            return Ok(vacunaciones);
        }

        // Ver una vacunación por ID
        [HttpGet("{id}")]
        [Authorize(Roles = "Veterinario, Administrador, Recepcionista")]
        public async Task<IActionResult> GetById(int id)
        {
            var vacunacion = await _service.GetById(id);

            if (vacunacion == null)
                return NotFound("La vacunación no existe.");

            return Ok(vacunacion);
        }

        // Registrar una vacunación: Tarea exclusiva del Veterinario o Administrador
        [HttpPost]
        [Authorize(Roles = "Veterinario, Administrador")]
        public async Task<IActionResult> Create(
            [FromBody] VacunacionCreateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var nueva = await _service.Create(dto);

            if (nueva == null)
                return BadRequest(
                    "La mascota, la vacuna o el veterinario no existen.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = nueva.IdVacunacion },
                nueva);
        }

        // Actualizar una vacunación: Exclusivo para Veterinarios y Administradores
        [HttpPut("{id}")]
        [Authorize(Roles = "Veterinario, Administrador")]
        public async Task<IActionResult> Update(
            int id, [FromBody] VacunacionUpdateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var vacunacion = await _service.Update(id, dto);

            if (vacunacion == null)
                return BadRequest(
                    "La vacunación no existe, o la mascota, vacuna o veterinario indicados no existen.");

            return Ok(vacunacion);
        }

        // Eliminar un registro de vacunación: Reservado únicamente para el Administrador
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var eliminado = await _service.Delete(id);

                if (!eliminado)
                    return NotFound("No se pudo encontrar el registro de vacunación a eliminar.");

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