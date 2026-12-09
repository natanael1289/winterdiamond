using Microsoft.AspNetCore.Authorization; // <-- Necesario para [Authorize]
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.CategoriaProducto;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Exige que cualquier petición tenga un token JWT válido por defecto
    public class CategoriaProductoController : ControllerBase
    {
        private readonly CategoriaProductoService _service;

        public CategoriaProductoController(
            CategoriaProductoService service)
        {
            _service = service;
        }

        // Ver todas las categorías: Accesible para todos los usuarios (Clientes, Recepcionistas, Veterinarios, Administradores)
        [HttpGet]
        [Authorize(Roles = "Cliente, Recepcionista, Veterinario, Administrador")]
        public async Task<IActionResult> GetAll()
        {
            var categorias = await _service.GetAll();
            return Ok(categorias);
        }

        // Ver una categoría por ID: Accesible para todos
        [HttpGet("{id}")]
        [Authorize(Roles = "Cliente, Recepcionista, Veterinario, Administrador")]
        public async Task<IActionResult> GetById(int id)
        {
            var categoria = await _service.GetById(id);

            if (categoria == null)
                return NotFound("No se encontró la categoría.");

            return Ok(categoria);
        }

        // Crear una categoría: Tarea de Recepcionistas y Administradores
        [HttpPost]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Create(
            [FromBody] CategoriaProductoCreateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var nueva = await _service.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = nueva.IdCategoria },
                nueva);
        }

        // Actualizar una categoría: Exclusivo para Recepcionistas y Administradores
        [HttpPut("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Update(
            int id, [FromBody] CategoriaProductoUpdateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var categoria = await _service.Update(id, dto);

            if (categoria == null)
                return NotFound("No se encontró la categoría a actualizar.");

            return Ok(categoria);
        }

        // Eliminar una categoría: Reservado estrictamente para el Administrador
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var eliminado = await _service.Delete(id);

                if (!eliminado)
                    return NotFound("No se encontró la categoría a eliminar.");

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