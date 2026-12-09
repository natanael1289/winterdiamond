using Microsoft.AspNetCore.Authorization; // <-- Necesario para [Authorize]
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.TipoConsulta;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Exige que cualquier petición tenga un token JWT válido por defecto
    public class TipoConsultaController : ControllerBase
    {
        private readonly TipoConsultaService _service;

        public TipoConsultaController(TipoConsultaService service)
        {
            _service = service;
        }

        // Ver todos los tipos de consulta: Accesible para Clientes y todo el personal de la clínica
        [HttpGet]
        [Authorize(Roles = "Cliente, Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> GetAll()
        {
            var tipos = await _service.GetAll();

            return Ok(tipos);
        }

        // Ver un tipo de consulta por ID: Accesible para Clientes y el personal
        [HttpGet("{id}")]
        [Authorize(Roles = "Cliente, Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> GetById(int id)
        {
            var tipo = await _service.GetById(id);

            if (tipo == null)
                return NotFound("No se encontró el tipo de consulta.");

            return Ok(tipo);
        }

        // Crear un tipo de consulta: Tarea de gestión para Recepcionistas y Administradores
        [HttpPost]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Create(
            [FromBody] TipoConsultaCreateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var nuevoTipo = await _service.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = nuevoTipo.IdTipoConsulta },
                nuevoTipo
            );
        }

        // Actualizar un tipo de consulta: Exclusivo para Recepcionistas y Administradores
        [HttpPut("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] TipoConsultaUpdateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var tipo = await _service.Update(id, dto);

            if (tipo == null)
                return NotFound("No se encontró el tipo de consulta a actualizar.");

            return Ok(tipo);
        }

        // Eliminar un tipo de consulta: Reservado estrictamente para el Administrador
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var eliminado = await _service.Delete(id);

                if (!eliminado)
                    return NotFound("No se encontró el tipo de consulta a eliminar.");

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