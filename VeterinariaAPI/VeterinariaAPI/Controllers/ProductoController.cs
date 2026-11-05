using Microsoft.AspNetCore.Authorization; // <-- Necesario para [Authorize]
using Microsoft.AspNetCore.Mvc;
using VeterinariaAPI.DTOs.Producto;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Exige que cualquier petición tenga un token JWT válido por defecto
    public class ProductoController : ControllerBase
    {
        private readonly ProductoService _service;

        public ProductoController(ProductoService service)
        {
            _service = service;
        }

        // Ver todos los productos: Accesible para cualquier usuario autenticado (Clientes, Recepcionistas, Veterinarios, Administradores)
        [HttpGet]
        [Authorize(Roles = "Cliente, Recepcionista, Veterinario, Administrador")]
        public async Task<IActionResult> GetAll()
        {
            var productos = await _service.GetAll();
            return Ok(productos);
        }

        // Ver un producto por ID: Accesible para todos los roles
        [HttpGet("{id}")]
        [Authorize(Roles = "Cliente, Recepcionista, Veterinario, Administrador")]
        public async Task<IActionResult> GetById(int id)
        {
            var producto = await _service.GetById(id);

            if (producto == null)
                return NotFound("El producto no existe.");

            return Ok(producto);
        }

        // Crear un producto: Tarea de Recepcionistas y Administradores
        [HttpPost]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Create(
            [FromBody] ProductoCreateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var nuevo = await _service.Create(dto);

            if (nuevo == null)
                return BadRequest("La categoría indicada no existe.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = nuevo.IdProducto },
                nuevo);
        }

        // Actualizar un producto: Exclusivo para Recepcionistas y Administradores
        [HttpPut("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Update(
            int id, [FromBody] ProductoUpdateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var producto = await _service.Update(id, dto);

            if (producto == null)
                return BadRequest(
                    "El producto no existe o la categoría indicada no existe.");

            return Ok(producto);
        }

        // Eliminar un producto: Reservado estrictamente para el Administrador
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminado = await _service.Delete(id);

            if (!eliminado)
                return NotFound("No se encontró el producto a eliminar.");

            return NoContent();
        }
    }
}