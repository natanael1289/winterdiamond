using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.Turno;
using VeterinariaAPI.Services;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TurnoController : ControllerBase
    {
        private readonly ITurnoService _service;

        public TurnoController(ITurnoService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> GetAll()
        {
            var turnos = await _service.GetAll();
            return Ok(turnos);
        }

        [HttpGet("buscar")]
        [Authorize(Roles = "Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> Buscar(
            [FromQuery] string? nombre = null,
            [FromQuery] string? estado = null,
            [FromQuery] string? tipoTurno = null,
            [FromQuery] DateTime? fecha = null,
            [FromQuery] int? idVeterinario = null,
            [FromQuery] int? idMascota = null,
            [FromQuery] int pagina = 1,
            [FromQuery] int tamano = 5)
        {
            try
            {
                var resultado = await _service.BuscarAsync(
                    nombre,
                    estado,
                    tipoTurno,
                    fecha,
                    idVeterinario,
                    idMascota,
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
        [Authorize(Roles = "Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> GetById(int id)
        {
            var turno = await _service.GetById(id);

            if (turno == null)
                return NotFound("El turno no existe.");

            return Ok(turno);
        }

        [HttpPost]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Create([FromBody] TurnoCreateDTO dto)
        {
            var nuevoTurno = await _service.Create(dto);

            if (nuevoTurno == null)
                return BadRequest(
                    "No se pudo crear el turno. Verificá que la mascota exista, que el tipo de turno sea correcto, que el servicio o veterinario exista según corresponda y que el horario esté disponible."
                );

            return CreatedAtAction(
                nameof(GetById),
                new { id = nuevoTurno.IdTurno },
                nuevoTurno
            );
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] TurnoUpdateDTO dto)
        {
            var turno = await _service.Update(id, dto);

            if (turno == null)
                return BadRequest(
                    "No se pudo actualizar el turno. Verificá que exista, que la mascota y los datos asociados sean válidos y que el horario esté disponible."
                );

            return Ok(turno);
        }

        [HttpPut("{id}/confirmar")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Confirmar(int id)
        {
            var turno = await _service.Confirmar(id);

            if (turno == null)
                return BadRequest(
                    "No se pudo confirmar el turno. Verificá que exista y que no esté realizado ni cancelado."
                );

            return Ok(turno);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador, Recepcionista")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var turno = await _service.GetById(id);

                if (turno == null)
                    return NotFound(new
                    {
                        mensaje = "No se encontró el turno a eliminar."
                    });

                if (!await _service.Delete(id))
                {
                    return Conflict(new
                    {
                        mensaje = "Este dato no se puede borrar porque tiene registros asociados."
                    });
                }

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
