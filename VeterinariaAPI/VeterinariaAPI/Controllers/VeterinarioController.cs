using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.Veterinario;
using VeterinariaAPI.Services;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class VeterinarioController : ControllerBase
    {
        private readonly IVeterinarioService _service;

        public VeterinarioController(IVeterinarioService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Cliente, Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> GetAll()
        {
            var veterinarios = await _service.GetAll();

            return Ok(veterinarios);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Cliente, Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> GetById(int id)
        {
            var veterinario = await _service.GetById(id);

            if (veterinario == null)
                return NotFound("No se encontró el veterinario.");

            return Ok(veterinario);
        }

        [HttpPost]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Create(
            [FromBody] VeterinarioCreateDTO dto)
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

        [HttpPut("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] VeterinarioUpdateDTO dto)
        {
            var veterinario = await _service.Update(id, dto);

            if (veterinario == null)
                return NotFound("No se encontró el veterinario a actualizar.");

            return Ok(veterinario);
        }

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
