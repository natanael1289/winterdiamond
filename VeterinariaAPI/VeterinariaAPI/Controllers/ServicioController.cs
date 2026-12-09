using Microsoft.AspNetCore.Authorization; // <-- Necesario para [Authorize]
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.Servicio;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Exige que cualquier petición tenga un token JWT válido por defecto
    public class ServicioController : ControllerBase
    {
        private readonly ServicioService _service;

        public ServicioController(ServicioService service)
        {
            _service = service;
        }

        // Ver todos los servicios: Accesible para Clientes y todo el personal de la clínica
        [HttpGet]
        [Authorize(Roles = "Cliente, Veterinario, Recepcionista, Administrador")]
        public ActionResult<List<ServicioResponseDTO>> GetAll()
        {
            return Ok(_service.GetAll());
        }

        // Ver un servicio por ID: Accesible para Clientes y el personal
        [HttpGet("{id}")]
        [Authorize(Roles = "Cliente, Veterinario, Recepcionista, Administrador")]
        public ActionResult<ServicioResponseDTO> GetById(int id)
        {
            var servicio = _service.GetById(id);

            if (servicio == null)
                return NotFound(new { mensaje = "Servicio no encontrado." });

            return Ok(servicio);
        }

        // Crear un servicio: Tarea de gestión permitida para Recepcionistas y Administradores
        [HttpPost]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public ActionResult<ServicioResponseDTO> Create(
            [FromBody] ServicioCreateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var servicio = _service.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = servicio.IdServicio },
                servicio
            );
        }

        // Actualizar un servicio: Exclusivo para Recepcionistas y Administradores
        [HttpPut("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public ActionResult<ServicioResponseDTO> Update(
            int id,
            [FromBody] ServicioUpdateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var servicio = _service.Update(id, dto);

            if (servicio == null)
                return NotFound(new { mensaje = "Servicio no encontrado." });

            return Ok(servicio);
        }

        // Eliminar un servicio: Reservado estrictamente para el Administrador
        [HttpDelete("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public IActionResult Delete(int id)
        {
            var servicio = _service.GetById(id);

            if (servicio == null)
                return NotFound(new { mensaje = "Servicio no encontrado." });

            if (_service.EstaEnUso(id))
                return Conflict(new
                {
                    mensaje = "Este dato no se puede borrar porque tiene registros asociados."
                });

            try
            {
                _service.Delete(id);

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