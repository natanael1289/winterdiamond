using Microsoft.AspNetCore.Authorization; // <-- Necesario para [Authorize]
using Microsoft.AspNetCore.Mvc;
using VeterinariaAPI.DTOs.Contratacion;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador")] // Control de acceso estricto a nivel de controlador: Solo el Administrador
    public class ContratacionController : ControllerBase
    {
        private readonly ContratacionService _service;

        public ContratacionController(ContratacionService service)
        {
            _service = service;
        }

        // Ver todas las contrataciones: Exclusivo para el Administrador
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var contrataciones = await _service.GetAll();

            return Ok(contrataciones);
        }

        // Ver una contratación por ID: Exclusivo para el Administrador
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var contratacion = await _service.GetById(id);

            if (contratacion == null)
                return NotFound("No se encontró la contratación.");

            return Ok(contratacion);
        }

        // Crear un contrato: Exclusivo para el Administrador
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ContratacionCreateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var nuevaContratacion = await _service.Create(dto);

            if (nuevaContratacion == null)
                return NotFound("El empleado indicado no existe.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = nuevaContratacion.IdContratacion },
                nuevaContratacion
            );
        }

        // Actualizar un contrato: Exclusivo para el Administrador
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] ContratacionUpdateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var contratacion = await _service.Update(id, dto);

            if (contratacion == null)
                return NotFound("No se encontró la contratación o el empleado indicado.");

            return Ok(contratacion);
        }

        // Eliminar un contrato: Exclusivo para el Administrador
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminado = await _service.Delete(id);

            if (!eliminado)
                return NotFound("No se encontró la contratación a eliminar.");

            return NoContent();
        }
    }
}