using Microsoft.AspNetCore.Authorization; // <-- Necesario para [Authorize]
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.Gasto;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Exige que cualquier petición tenga un token JWT válido por defecto
    public class GastoController : ControllerBase
    {
        private readonly GastoService _service;

        public GastoController(GastoService service)
        {
            _service = service;
        }

        // Ver todos los gastos: Exclusivo para Recepcionistas y Administradores
        [HttpGet]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public ActionResult<List<GastoResponseDTO>> GetAll()
        {
            return Ok(_service.GetAll());
        }

        // Ver un gasto específico por ID
        [HttpGet("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public ActionResult<GastoResponseDTO> GetById(int id)
        {
            var gasto = _service.GetById(id);

            if (gasto == null)
                return NotFound(new { mensaje = "Gasto no encontrado." });

            return Ok(gasto);
        }

        // Registrar un gasto: Permitido para Recepcionistas (egresos de caja) y Administradores
        [HttpPost]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public ActionResult<GastoResponseDTO> Create(
            [FromBody] GastoCreateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var gasto = _service.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = gasto.IdGasto },
                gasto
            );
        }

        // Actualizar un gasto: Exclusivo para el Administrador para evitar alteración de balances
        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador")]
        public ActionResult<GastoResponseDTO> Update(
            int id, [FromBody] GastoUpdateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var gasto = _service.Update(id, dto);

            if (gasto == null)
                return NotFound(new { mensaje = "Gasto no encontrado." });

            return Ok(gasto);
        }

        // Eliminar un gasto: Reservado estrictamente para el Administrador por auditoría financiera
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