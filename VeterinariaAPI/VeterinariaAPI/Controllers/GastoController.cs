using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.Gasto;
using VeterinariaAPI.Services;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class GastoController : ControllerBase
    {
        private readonly IGastoService _service;

        public GastoController(IGastoService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public ActionResult<List<GastoResponseDTO>> GetAll()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("buscar")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Buscar(
            [FromQuery] string? concepto = null,
            [FromQuery] string? tipoGasto = null,
            [FromQuery] DateTime? fechaDesde = null,
            [FromQuery] DateTime? fechaHasta = null,
            [FromQuery] int pagina = 1,
            [FromQuery] int tamano = 5)
        {
            try
            {
                var resultado = await _service.BuscarAsync(
                    concepto,
                    tipoGasto,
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
        [Authorize(Roles = "Recepcionista, Administrador")]
        public ActionResult<GastoResponseDTO> GetById(int id)
        {
            var gasto = _service.GetById(id);

            if (gasto == null)
                return NotFound(new { mensaje = "Gasto no encontrado." });

            return Ok(gasto);
        }

        [HttpPost]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public ActionResult<GastoResponseDTO> Create(
            [FromBody] GastoCreateDTO dto)
        {
            var gasto = _service.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = gasto.IdGasto },
                gasto
            );
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador")]
        public ActionResult<GastoResponseDTO> Update(
            int id, [FromBody] GastoUpdateDTO dto)
        {
            var gasto = _service.Update(id, dto);

            if (gasto == null)
                return NotFound(new { mensaje = "Gasto no encontrado." });

            return Ok(gasto);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public IActionResult Delete(int id)
        {
            try
            {
                if (!_service.Delete(id))
                    return NotFound(new { mensaje = "Gasto no encontrado." });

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
