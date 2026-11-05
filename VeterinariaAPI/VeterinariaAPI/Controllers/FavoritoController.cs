using Microsoft.AspNetCore.Authorization; // <-- Necesario para [Authorize]
using Microsoft.AspNetCore.Mvc;
using VeterinariaAPI.DTOs.Favorito;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Exige que cualquier petición tenga un token JWT válido por defecto
    public class FavoritoController : ControllerBase
    {
        private readonly FavoritoService _service;

        public FavoritoController(FavoritoService service)
        {
            _service = service;
        }

        // Ver todos los favoritos: Tarea de supervisión para Recepcionistas y Administradores
        [HttpGet]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<List<FavoritoResponseDTO>>> GetAll()
        {
            var favoritos = await _service.GetAll();
            return Ok(favoritos);
        }

        // Ver un favorito específico por ID: Accesible para Clientes y Personal autorizado
        [HttpGet("{id}")]
        [Authorize(Roles = "Cliente, Recepcionista, Administrador")]
        public async Task<ActionResult<FavoritoResponseDTO>> GetById(int id)
        {
            var favorito = await _service.GetById(id);

            if (favorito == null)
                return NotFound("No se encontró el favorito.");

            return Ok(favorito);
        }

        // Agregar un producto a favoritos: Permitido para Clientes y Personal
        [HttpPost]
        [Authorize(Roles = "Cliente, Recepcionista, Administrador")]
        public async Task<ActionResult<FavoritoResponseDTO>> Create(
            [FromBody] FavoritoCreateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var favorito = await _service.Create(dto);

            if (favorito == null)
                return BadRequest(
                    "El cliente o el producto no existen, o el producto ya está en favoritos.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = favorito.IdFavorito },
                favorito);
        }

        // Actualizar un favorito: Permitido para Clientes y Personal autorizado
        [HttpPut("{id}")]
        [Authorize(Roles = "Cliente, Recepcionista, Administrador")]
        public async Task<ActionResult<FavoritoResponseDTO>> Update(
            int id, [FromBody] FavoritoUpdateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var favorito = await _service.Update(id, dto);

            if (favorito == null)
                return BadRequest(
                    "No se encontró el favorito, el cliente o el producto, o la combinación ya existe.");

            return Ok(favorito);
        }

        // Eliminar un favorito: Permitido para el Cliente (quitar de favoritos) o el Personal
        [HttpDelete("{id}")]
        [Authorize(Roles = "Cliente, Recepcionista, Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            bool eliminado = await _service.Delete(id);

            if (!eliminado)
                return NotFound("No se encontró el favorito.");

            return NoContent();
        }
    }
}