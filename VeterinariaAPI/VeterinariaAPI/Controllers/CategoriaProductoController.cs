using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.CategoriaProducto;
using VeterinariaAPI.Services;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CategoriaProductoController : ControllerBase
    {
        private readonly ICategoriaProductoService _service;

        public CategoriaProductoController(
            ICategoriaProductoService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Cliente, Recepcionista, Veterinario, Administrador")]
        public async Task<IActionResult> GetAll()
        {
            var categorias = await _service.GetAll();
            return Ok(categorias);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Cliente, Recepcionista, Veterinario, Administrador")]
        public async Task<IActionResult> GetById(int id)
        {
            var categoria = await _service.GetById(id);

            if (categoria == null)
                return NotFound("No se encontró la categoría.");

            return Ok(categoria);
        }

        [HttpPost]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Create(
            [FromBody] CategoriaProductoCreateDTO dto)
        {
            var nueva = await _service.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = nueva.IdCategoria },
                nueva);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Update(
            int id, [FromBody] CategoriaProductoUpdateDTO dto)
        {
            var categoria = await _service.Update(id, dto);

            if (categoria == null)
                return NotFound("No se encontró la categoría a actualizar.");

            return Ok(categoria);
        }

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
