using Microsoft.AspNetCore.Authorization; // <-- Necesario para [Authorize]
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.Veterinario;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Exige que cualquier petición tenga un token JWT válido por defecto
    public class VeterinarioController : ControllerBase
    {
        private readonly VeterinarioService _service;

        public VeterinarioController(VeterinarioService service)
        {
            _service = service;
        }

        // Ver todos los veterinarios: Accesible para Clientes y todo el personal de la clínica
        [HttpGet]
        [Authorize(Roles = "Cliente, Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> GetAll()
        {
            var veterinarios = await _service.GetAll();

            return Ok(veterinarios);
        }

        // Ver un veterinario por ID: Accesible para Clientes y el personal
        [HttpGet("{id}")]
        [Authorize(Roles = "Cliente, Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> GetById(int id)
        {
            var veterinario = await _service.GetById(id);

            if (veterinario == null)
                return NotFound("No se encontró el veterinario.");

            return Ok(veterinario);
        }

        // Registrar un perfil de veterinario: Permitido para Recepcionistas y Administradores
        [HttpPost]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Create(
            [FromBody] VeterinarioCreateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var nuevoVeterinario = await _service.Create(dto);

            if (nuevoVeterinario == null)
                return NotFound("El empleado indicado no existe.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = nuevoVeterinario.IdEmpleado },
                nuevoVeterinario
            );
        }

        // Actualizar un perfil de veterinario: Exclusivo para Recepcionistas y Administradores
        [HttpPut("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] VeterinarioUpdateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var veterinario = await _service.Update(id, dto);

            if (veterinario == null)
                return NotFound("No se encontró el veterinario a actualizar.");

            return Ok(veterinario);
        }

        // Eliminar un perfil de veterinario: Reservado estrictamente para el Administrador
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var eliminado = await _service.Delete(id);

                if (!eliminado)
                    return NotFound("No se encontró el veterinario a eliminar.");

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