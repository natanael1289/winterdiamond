using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using VeterinariaAPI.DTOs.Cliente;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController : ControllerBase
    {
        private readonly ClienteService _service;

        public ClienteController(ClienteService service)
        {
            _service = service;
        }

        // GET: api/Cliente
        // Obtener todos los clientes. Solo personal autorizado.
        [HttpGet]
        [Authorize(Roles = "Recepcionista, Empleado,Administrador")]
        public async Task<IActionResult> GetAll()
        {
            var clientes = await _service.GetAll();
            return Ok(clientes);
        }

        // GET: api/Cliente/mi-registro
        // Consultar el perfil del usuario autenticado.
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

        // GET: api/Cliente/{id}
        // Obtener un cliente por su ID.
        [HttpGet("{id}")]
        [Authorize(Roles = "Recepcionista,Empleado,Administrador")]
        public async Task<IActionResult> GetById(int id)
        {
            var cliente = await _service.GetById(id);

            if (cliente == null)
                return NotFound();

            return Ok(cliente);
        }

        // POST: api/Cliente
        // Crear un cliente desde el personal autorizado.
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

        // POST: api/Cliente/mi-registro
        // Registrar los datos del cliente que inició sesión.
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


        // PUT: api/Cliente/mi-registro
        // Actualizar el perfil del cliente autenticado.
        [HttpPut("mi-registro")]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> UpdateMyProfile(
            [FromBody] ClienteUpdateDTO dto)
        {
            var claim = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(claim, out var userId))
                return Unauthorized();

            // Buscar el cliente asociado al usuario autenticado.
            var clienteActual = await _service.GetForUser(userId);

            if (clienteActual == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró tu perfil de cliente."
                });
            }

            // Actualizar usando el ID obtenido de la sesión,
            // nunca uno enviado por el cliente web.
            var clienteActualizado = await _service.Update(
                clienteActual.IdCliente,
                dto);

            if (clienteActualizado == null)
                return NotFound();

            return Ok(clienteActualizado);
        }


        // PUT: api/Cliente/{id}
        // Actualizar los datos de un cliente.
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

        // DELETE: api/Cliente/{id}
        // Eliminar un cliente.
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
                    mensaje = "No se puede eliminar este cliente porque tiene mascotas u otros registros asociados."
                });
            }
        }
    }
}
