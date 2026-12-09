using Microsoft.AspNetCore.Authorization; // <-- Necesario para [Authorize]
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.Vacuna;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Exige que cualquier petición tenga un token JWT válido por defecto
    public class VacunaController : ControllerBase
    {
        private readonly VacunaService _service;

        public VacunaController(VacunaService service)
        {
            _service = service;
        }

        // Ver todas las vacunas: Accesible para Clientes y todo el personal de la clínica
        [HttpGet]
        [Authorize(Roles = "Cliente, Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> GetAll()
        {
            var vacunas = await _service.GetAll();

            return Ok(vacunas);
        }

        // Ver una vacuna por ID: Accesible para Clientes y el personal
        [HttpGet("{id}")]
        [Authorize(Roles = "Cliente, Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> GetById(int id)
        {
            var vacuna = await _service.GetById(id);

            if (vacuna == null)
                return NotFound("No se encontró la vacuna.");

            return Ok(vacuna);
        }

        // Crear una vacuna: Permitido para Veterinarios, Recepcionistas y Administradores
        [HttpPost]
        [Authorize(Roles = "Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> Create(
            [FromBody] VacunaCreateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var nuevaVacuna = await _service.Create(dto);

            if (nuevaVacuna == null)
                return BadRequest("No se pudo registrar la vacuna.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = nuevaVacuna.IdVacuna },
                nuevaVacuna
            );
        }

        // Actualizar una vacuna: Permitido para Veterinarios, Recepcionistas y Administradores
        [HttpPut("{id}")]
        [Authorize(Roles = "Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] VacunaUpdateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var vacuna = await _service.Update(id, dto);

            if (vacuna == null)
                return NotFound("No se encontró la vacuna a actualizar.");

            return Ok(vacuna);
        }

        // Eliminar una vacuna: Reservado estrictamente para el Administrador
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var eliminado = await _service.Delete(id);

                if (!eliminado)
                    return NotFound("No se encontró la vacuna a eliminar.");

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