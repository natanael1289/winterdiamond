
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.Receta;
using VeterinariaAPI.Services;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RecetaController : ControllerBase
    {
        private readonly IRecetaService _service;

        public RecetaController(IRecetaService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Veterinario, Administrador, Recepcionista")]
        public ActionResult<List<RecetaResponseDTO>> GetAll()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("buscar")]
        [Authorize(Roles = "Veterinario, Administrador, Recepcionista")]
        public async Task<IActionResult> Buscar(
            [FromQuery] string? nombre = null,
            [FromQuery] int? idConsulta = null,
            [FromQuery] DateTime? fechaDesde = null,
            [FromQuery] DateTime? fechaHasta = null,
            [FromQuery] int pagina = 1,
            [FromQuery] int tamano = 5)
        {
            try
            {
                var resultado = await _service.BuscarAsync(
                    nombre,
                    idConsulta,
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
        public ActionResult<RecetaResponseDTO> GetById(int id)
        {
            var receta = _service.GetById(id);

            if (receta == null)
                return NotFound(new { mensaje = "Receta no encontrada." });

            return Ok(receta);
        }

        [HttpPost]
        [Authorize(Roles = "Veterinario, Administrador")]
        public ActionResult<RecetaResponseDTO> Create([FromBody] RecetaCreateDTO dto)
        {
            if (!_service.ConsultaDisponible(dto.IdConsulta))
            {
                return BadRequest(new
                {
                    mensaje = "La consulta no existe o ya tiene una receta."
                });
            }

            var receta = _service.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = receta.IdReceta },
                receta
            );
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Veterinario, Administrador")]
        public ActionResult<RecetaResponseDTO> Update(
            int id, [FromBody] RecetaUpdateDTO dto)
        {
            if (_service.GetById(id) == null)
                return NotFound(new { mensaje = "Receta no encontrada." });

            if (!_service.ConsultaDisponible(dto.IdConsulta, id))
            {
                return BadRequest(new
                {
                    mensaje = "La consulta no existe o ya tiene otra receta."
                });
            }

            var receta = _service.Update(id, dto);

            return Ok(receta);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public IActionResult Delete(int id)
        {
            if (_service.GetById(id) == null)
                return NotFound(new { mensaje = "Receta no encontrada." });

            if (_service.TieneDetalles(id))
            {
                return Conflict(new
                {
                    mensaje = "Este dato no se puede borrar porque tiene registros asociados."
                });
            }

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
