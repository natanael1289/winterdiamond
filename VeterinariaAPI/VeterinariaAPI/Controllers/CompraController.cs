using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.Compra;
using VeterinariaAPI.Services;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CompraController : ControllerBase
    {
        private readonly ICompraService _service;

        public CompraController(ICompraService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<List<CompraResponseDTO>>> GetAll()
        {
            var compras = await _service.GetAll();
            return Ok(compras);
        }

        [HttpGet("buscar")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Buscar(
            [FromQuery] string? proveedor = null,
            [FromQuery] DateTime? fechaDesde = null,
            [FromQuery] DateTime? fechaHasta = null,
            [FromQuery] int pagina = 1,
            [FromQuery] int tamano = 5)
        {
            try
            {
                var resultado = await _service.BuscarAsync(
                    proveedor,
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
        public async Task<ActionResult<CompraResponseDTO>> GetById(int id)
        {
            var compra = await _service.GetById(id);

            if (compra == null)
                return NotFound("No se encontró la compra.");

            return Ok(compra);
        }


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


        [HttpPut("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<CompraResponseDTO>> Update(
            int id, [FromBody] CompraUpdateDTO dto)
        {
            var compra = await _service.Update(id, dto);

            if (compra == null)
                return BadRequest(
                    "No se encontró la compra, el proveedor o el empleado.");

            return Ok(compra);
        }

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
