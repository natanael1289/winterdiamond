using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using VeterinariaAPI.DTOs.Cliente;
using VeterinariaAPI.Services;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController : ControllerBase
    {
        private readonly IClienteService _service;

        public ClienteController(IClienteService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Recepcionista, Empleado,Administrador")]
        public async Task<IActionResult> GetAll()
        {
            var clientes = await _service.GetAll();
            return Ok(clientes);
        }

        [HttpGet("buscar")]
        [Authorize(Roles = "Recepcionista, Empleado,Administrador")]
        public async Task<IActionResult> Buscar(
            [FromQuery] string? nombre = null,
            [FromQuery] string? documento = null,
            [FromQuery] string? telefono = null,
            [FromQuery] string? mail = null,
            [FromQuery] int pagina = 1,
            [FromQuery] int tamano = 5)
        {
            try
            {
                var resultado = await _service.BuscarAsync(
                    nombre,
                    documento,
                    telefono,
                    mail,
                    pagina,
                    tamano);

                return Ok(resultado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("mi-registro")]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> GetMyProfile()
        {
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(claim, out var userId))
                return Unauthorized();

            var cliente = await _service.GetForUser(userId);

            if (cliente == null)
            {
                return NotFound(new
                {
                    mensaje = "Todavía no completaste tu registro de cliente."
                });
            }

            return Ok(cliente);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Recepcionista,Empleado,Administrador")]
        public async Task<IActionResult> GetById(int id)
        {
            var cliente = await _service.GetById(id);

            if (cliente == null)
                return NotFound();

            return Ok(cliente);
        }

        [HttpPost]
        [Authorize(Roles = "Empleado,Administrador,Recepcionista")]
        public async Task<IActionResult> Create(
            [FromBody] ClienteCreateDTO dto)
        {
            var nuevoCliente = await _service.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = nuevoCliente.IdCliente },
                nuevoCliente);
        }

        [HttpPost("mi-registro")]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> RegisterForCurrentUser(
            [FromBody] ClienteCreateDTO dto)
        {
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(claim, out var userId))
                return Unauthorized();

            try
            {
                var cliente = await _service.RegisterForUser(userId, dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = cliente.IdCliente },
                    cliente);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { mensaje = ex.Message });
            }
        }


        [HttpPut("mi-registro")]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> UpdateMyProfile(
            [FromBody] ClienteUpdateDTO dto)
        {
            var claim = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(claim, out var userId))
                return Unauthorized();

            var clienteActual = await _service.GetForUser(userId);

            if (clienteActual == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró tu perfil de cliente."
                });
            }

            var clienteActualizado = await _service.Update(
                clienteActual.IdCliente,
                dto);

            if (clienteActualizado == null)
                return NotFound();

            return Ok(clienteActualizado);
        }


        [HttpPut("{id}")]
        [Authorize(Roles = "Empleado,Administrador")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] ClienteUpdateDTO dto)
        {
            var cliente = await _service.Update(id, dto);

            if (cliente == null)
                return NotFound();

            return Ok(cliente);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Recepcionista, Empleado,Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var eliminado = await _service.Delete(id);

                if (!eliminado)
                    return NotFound();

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
