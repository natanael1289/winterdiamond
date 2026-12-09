using Microsoft.AspNetCore.Authorization; // <-- Necesario para [Authorize]
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.Compra;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Exige que cualquier petición tenga un token JWT válido por defecto
    public class CompraController : ControllerBase
    {
        private readonly CompraService _service;

        public CompraController(CompraService service)
        {
            _service = service;
        }

        // Ver todas las compras: Tarea interna para Recepcionistas y Administradores
        [HttpGet]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<List<CompraResponseDTO>>> GetAll()
        {
            var compras = await _service.GetAll();
            return Ok(compras);
        }

        // Ver una compra por ID
        [HttpGet("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<CompraResponseDTO>> GetById(int id)
        {
            var compra = await _service.GetById(id);

            if (compra == null)
                return NotFound("No se encontró la compra.");

            return Ok(compra);
        }

        // Registrar una compra a un proveedor: Permitido para Recepcionistas y Administradores

        [HttpPost]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<CompraResponseDTO>> Create(
            [FromBody] CompraCreateDTO dto)
        {
            var compra = await _service.Create(dto);

            if (compra == null)
                return BadRequest("El proveedor o el empleado no existen.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = compra.IdCompra },
                compra);
        }

        // Reposición asistida: crea la compra, los detalles y suma el stock.
        [HttpPost("reposicion")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<CompraResponseDTO>> Reposicion(
            [FromBody] CompraReposicionCreateDTO dto)
        {
            var compra = await _service.CreateReposicion(dto);

            if (compra == null)
                return BadRequest(
                    "El proveedor, el producto o la cantidad indicada no son válidos.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = compra.IdCompra },
                compra);
        }


        // Actualizar una compra: Exclusivo para Recepcionistas y Administradores
        [HttpPut("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<CompraResponseDTO>> Update(
            int id, [FromBody] CompraUpdateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var compra = await _service.Update(id, dto);

            if (compra == null)
                return BadRequest(
                    "No se encontró la compra, el proveedor o el empleado.");

            return Ok(compra);
        }

        // Eliminar o anular una compra: Reservado estrictamente para el Administrador por seguridad financiera y fiscal
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                bool eliminado = await _service.Delete(id);

                if (!eliminado)
                    return NotFound("No se encontró la compra.");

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