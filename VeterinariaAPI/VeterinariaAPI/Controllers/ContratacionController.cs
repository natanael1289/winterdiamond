using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.Contratacion;
using VeterinariaAPI.Services;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador")]
    public class ContratacionController : ControllerBase
    {
        private readonly IContratacionService _service;

        public ContratacionController(IContratacionService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var contrataciones = await _service.GetAll();

            return Ok(contrataciones);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var contratacion = await _service.GetById(id);

            if (contratacion == null)
                return NotFound("No se encontró la contratación.");

            return Ok(contratacion);
        }

        [HttpGet("empleado/{idEmpleado}")]
        public async Task<IActionResult> GetByEmpleado(int idEmpleado)
        {
            var contrataciones = await _service.GetByEmpleado(idEmpleado);

            return Ok(contrataciones);
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ContratacionCreateDTO dto)
        {
            try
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
            catch (InvalidOperationException ex)
            {
                return Conflict(new { mensaje = ex.Message });
            }
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] ContratacionUpdateDTO dto)
        {
            try
            {
                var contratacion = await _service.Update(id, dto);

                if (contratacion == null)
                    return NotFound("No se encontró la contratación.");

                return Ok(contratacion);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { mensaje = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var eliminado = await _service.Delete(id);

                if (!eliminado)
                    return NotFound("No se encontró la contratación a eliminar.");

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
