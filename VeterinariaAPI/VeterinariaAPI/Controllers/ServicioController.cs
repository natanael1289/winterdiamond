using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.Servicio;
using VeterinariaAPI.Services;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ServicioController : ControllerBase
    {
        private readonly IServicioService _service;

        public ServicioController(IServicioService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Cliente, Veterinario, Recepcionista, Administrador")]
        public ActionResult<List<ServicioResponseDTO>> GetAll()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("buscar")]
        [Authorize(Roles = "Cliente, Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> Buscar(
            [FromQuery] string? nombre = null,
            [FromQuery] string? descripcion = null,
            [FromQuery] int pagina = 1,
            [FromQuery] int tamano = 5)
        {
            try
            {
                var resultado = await _service.BuscarAsync(
                    nombre,
                    descripcion,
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
        public ActionResult<ServicioResponseDTO> GetById(int id)
        {
            var servicio = _service.GetById(id);

            if (servicio == null)
                return NotFound(new { mensaje = "Servicio no encontrado." });

            return Ok(servicio);
        }

        [HttpPost]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public ActionResult<ServicioResponseDTO> Create(
            [FromBody] ServicioCreateDTO dto)
        {
            var servicio = _service.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = servicio.IdServicio },
                servicio
            );
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public ActionResult<ServicioResponseDTO> Update(
            int id,
            [FromBody] ServicioUpdateDTO dto)
        {
            var servicio = _service.Update(id, dto);

            if (servicio == null)
                return NotFound(new { mensaje = "Servicio no encontrado." });

            return Ok(servicio);
        }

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
