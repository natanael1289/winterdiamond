using Microsoft.AspNetCore.Authorization; // <-- Necesario para [Authorize]
using Microsoft.AspNetCore.Mvc;
using VeterinariaAPI.DTOs.Carrito;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Exige que cualquier petición tenga un token JWT válido por defecto
    public class CarritoController : ControllerBase
    {
        private readonly CarritoService _service;

        public CarritoController(CarritoService service)
        {
            _service = service;
        }

        // Ver todos los carritos: Generalmente una tarea de supervisión para Administradores y Recepcionistas
        [HttpGet]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> GetAll([FromQuery] string? orden = null)
        {
            var carritos = await _service.GetAll(orden);
            return Ok(carritos);
        }

        // Ver un carrito por ID: Accesible para el personal o el cliente dueño del carrito
        [HttpGet("{id}")]
        [Authorize(Roles = "Cliente, Recepcionista, Administrador")]
        public async Task<IActionResult> GetById(int id)
        {
            var carrito = await _service.GetById(id);

            if (carrito == null)
                return NotFound("No se encontró el carrito.");

            return Ok(carrito);
        }

        // Crear un carrito: Permitido para Clientes (al armar su compra) y Recepcionistas/Administradores
        [HttpPost]
        [Authorize(Roles = "Cliente, Recepcionista, Administrador")]
        public async Task<IActionResult> Create(
            [FromBody] CarritoCreateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var nuevo = await _service.Create(dto);

            if (nuevo == null)
                return BadRequest(
                    "El cliente no existe o ya tiene un carrito.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = nuevo.IdCarrito },
                nuevo);
        }

        // Actualizar un carrito: Accesible para Clientes y Personal autorizado
        [HttpPut("{id}")]
        [Authorize(Roles = "Cliente, Recepcionista, Administrador")]
        public async Task<IActionResult> Update(
            int id, [FromBody] CarritoUpdateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var carrito = await _service.Update(id, dto);

            if (carrito == null)
                return BadRequest(
                    "El carrito o el cliente no existen, o el cliente ya tiene otro carrito.");

            return Ok(carrito);
        }

        // Eliminar un carrito: Permitido para el Cliente (vaciar/borrar carrito) o el Administrador
        [HttpDelete("{id}")]
        [Authorize(Roles = "Cliente, Recepcionista, Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminado = await _service.Delete(id);

            if (!eliminado)
                return NotFound("No se encontró el carrito a eliminar.");

            return NoContent();
        }
    }
}