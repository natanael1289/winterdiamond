using Microsoft.AspNetCore.Authorization; // <-- Asegúrate de incluir este using para [Authorize]
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.Turno;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Opcional pero recomendado: exige que cualquier petición tenga un token válido por defecto
    public class TurnoController : ControllerBase
    {
        private readonly TurnoService _service;

        public TurnoController(TurnoService service)
        {
            _service = service;
        }

        // Permitir ver todos los turnos a Veterinarios, Recepcionistas y Administradores
        [HttpGet]
        [Authorize(Roles = "Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> GetAll()
        {
            var turnos = await _service.GetAll();
            return Ok(turnos);
        }

        // Ver detalle de un turno específico
        [HttpGet("{id}")]
        [Authorize(Roles = "Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> GetById(int id)
        {
            var turno = await _service.GetById(id);

            if (turno == null)
                return NotFound("El turno no existe.");

            return Ok(turno);
        }

        // Crear un turno: Solo Recepcionistas y Administradores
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

        // Actualizar un turno: También reservado para Recepción y Administradores (o Veterinarios si cambian estados médicos)
        [HttpPut("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] TurnoUpdateDTO dto) // Buena práctica añadir [FromBody] explícitamente
        {
            var turno = await _service.Update(id, dto);

            if (turno == null)
                return BadRequest(
                    "No se pudo actualizar el turno. Verificá que exista, que la mascota y los datos asociados sean válidos y que el horario esté disponible."
                );

            return Ok(turno);
        }

        // Confirmar un turno solicitado por el cliente.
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

        // Eliminar un turno: Generalmente una tarea exclusiva del Administrador o Recepcionista con permisos altos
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