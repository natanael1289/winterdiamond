using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.Vacunacion;
using VeterinariaAPI.Services;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class VacunacionController : ControllerBase
    {
        private readonly IVacunacionService _service;

        public VacunacionController(IVacunacionService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Veterinario, Administrador, Recepcionista")]
        public async Task<IActionResult> GetAll()
        {
            var vacunaciones = await _service.GetAll();
            return Ok(vacunaciones);
        }

        [HttpGet("buscar")]
        [Authorize(Roles = "Veterinario, Administrador, Recepcionista")]
        public async Task<IActionResult> Buscar(
            [FromQuery] string? nombre = null,
            [FromQuery] int? idMascota = null,
            [FromQuery] int? idVacuna = null,
            [FromQuery] DateTime? fechaDesde = null,
            [FromQuery] DateTime? fechaHasta = null,
            [FromQuery] int pagina = 1,
            [FromQuery] int tamano = 5)
        {
            try
            {
                var resultado = await _service.BuscarAsync(
                    nombre,
                    idMascota,
                    idVacuna,
                    fechaDesde,
                    fechaHasta,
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
        [Authorize(Roles = "Veterinario, Administrador, Recepcionista")]
        public async Task<IActionResult> GetById(int id)
        {
            var vacunacion = await _service.GetById(id);

            if (vacunacion == null)
                return NotFound("La vacunación no existe.");

            return Ok(vacunacion);
        }

        [HttpPost]
        [Authorize(Roles = "Veterinario, Administrador")]
        public async Task<IActionResult> Create(
            [FromBody] VacunacionCreateDTO dto)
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

        [HttpPut("{id}")]
        [Authorize(Roles = "Veterinario, Administrador")]
        public async Task<IActionResult> Update(
            int id, [FromBody] VacunacionUpdateDTO dto)
        {
            var vacunacion = await _service.Update(id, dto);

            if (vacunacion == null)
                return BadRequest(
                    "La vacunación no existe, o la mascota, vacuna o veterinario indicados no existen.");

            return Ok(vacunacion);
        }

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
