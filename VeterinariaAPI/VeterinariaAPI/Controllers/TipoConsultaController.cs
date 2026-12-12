using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.TipoConsulta;
using VeterinariaAPI.Services;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TipoConsultaController : ControllerBase
    {
        private readonly ITipoConsultaService _service;

        public TipoConsultaController(ITipoConsultaService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Cliente, Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> GetAll()
        {
            var tipos = await _service.GetAll();

            return Ok(tipos);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Cliente, Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> GetById(int id)
        {
            var tipo = await _service.GetById(id);

            if (tipo == null)
                return NotFound("No se encontró el tipo de consulta.");

            return Ok(tipo);
        }

        [HttpPost]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Create(
            [FromBody] TipoConsultaCreateDTO dto)
        {
            var nuevoTipo = await _service.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = nuevoTipo.IdTipoConsulta },
                nuevoTipo
            );
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] TipoConsultaUpdateDTO dto)
        {
            var tipo = await _service.Update(id, dto);

            if (tipo == null)
                return NotFound("No se encontró el tipo de consulta a actualizar.");

            return Ok(tipo);
        }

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
