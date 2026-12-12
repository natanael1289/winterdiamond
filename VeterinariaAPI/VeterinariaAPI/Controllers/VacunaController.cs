using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.Vacuna;
using VeterinariaAPI.Services;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class VacunaController : ControllerBase
    {
        private readonly IVacunaService _service;

        public VacunaController(IVacunaService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Cliente, Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> GetAll()
        {
            var vacunas = await _service.GetAll();

            return Ok(vacunas);
        }

        [HttpGet("buscar")]
        [Authorize(Roles = "Cliente, Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> Buscar(
            [FromQuery] string? nombre = null,
            [FromQuery] int pagina = 1,
            [FromQuery] int tamano = 5)
        {
            try
            {
                var resultado = await _service.BuscarAsync(
                    nombre,
                    pagina,
                    tamano);

                return Ok(resultado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Cliente, Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> GetById(int id)
        {
            var vacuna = await _service.GetById(id);

            if (vacuna == null)
                return NotFound("No se encontró la vacuna.");

            return Ok(vacuna);
        }

        [HttpPost]
        [Authorize(Roles = "Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> Create(
            [FromBody] VacunaCreateDTO dto)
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

        [HttpPut("{id}")]
        [Authorize(Roles = "Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] VacunaUpdateDTO dto)
        {
            var vacuna = await _service.Update(id, dto);

            if (vacuna == null)
                return NotFound("No se encontró la vacuna a actualizar.");

            return Ok(vacuna);
        }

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
