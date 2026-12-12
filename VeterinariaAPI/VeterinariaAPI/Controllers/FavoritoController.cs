using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using VeterinariaAPI.DTOs.Favorito;
using VeterinariaAPI.Services;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FavoritoController : ControllerBase
    {
        private readonly IFavoritoService _service;
        private readonly IClienteService _clienteService;

        public FavoritoController(
            IFavoritoService service,
            IClienteService clienteService)
        {
            _service = service;
            _clienteService = clienteService;
        }

        [HttpGet]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<List<FavoritoResponseDTO>>> GetAll()
        {
            var favoritos = await _service.GetAll();
            return Ok(favoritos);
        }

        [HttpGet("mios")]
        [Authorize(Roles = "Cliente")]
        public async Task<ActionResult<List<FavoritoResponseDTO>>> GetMios()
        {
            var idCliente = await ObtenerIdClienteAsync();

            if (idCliente == null)
            {
                return NotFound(new
                {
                    mensaje = "No hay un perfil de cliente asociado a este usuario."
                });
            }

            return Ok(await _service.GetByCliente(idCliente.Value));
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<FavoritoResponseDTO>> GetById(int id)
        {
            var favorito = await _service.GetById(id);

            if (favorito == null)
                return NotFound("No se encontro el favorito.");

            return Ok(favorito);
        }

        [HttpPost]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<FavoritoResponseDTO>> Create(
            [FromBody] FavoritoCreateDTO dto)
        {
            var favorito = await _service.Create(dto);

            if (favorito == null)
                return BadRequest(
                    "El cliente o el producto no existen, o el producto ya esta en favoritos.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = favorito.IdFavorito },
                favorito);
        }

        [HttpPost("mi-favorito")]
        [Authorize(Roles = "Cliente")]
        public async Task<ActionResult<FavoritoResponseDTO>> CreateMio(
            [FromBody] FavoritoClienteCreateDTO dto)
        {
            var idCliente = await ObtenerIdClienteAsync();

            if (idCliente == null)
            {
                return NotFound(new
                {
                    mensaje = "No hay un perfil de cliente asociado a este usuario."
                });
            }

            var favorito = await _service.CreateForCliente(
                idCliente.Value, dto.IdProducto);

            if (favorito == null)
                return BadRequest(
                    "El producto no existe o ya esta en favoritos.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = favorito.IdFavorito },
                favorito);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<FavoritoResponseDTO>> Update(
            int id, [FromBody] FavoritoUpdateDTO dto)
        {
            var favorito = await _service.Update(id, dto);

            if (favorito == null)
                return BadRequest(
                    "No se encontro el favorito, el cliente o el producto, o la combinacion ya existe.");

            return Ok(favorito);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                bool eliminado = await _service.Delete(id);

                if (!eliminado)
                    return NotFound("No se encontro el favorito.");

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

        [HttpDelete("mi-favorito/{idProducto:int}")]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> DeleteMio(int idProducto)
        {
            var idCliente = await ObtenerIdClienteAsync();

            if (idCliente == null)
            {
                return NotFound(new
                {
                    mensaje = "No hay un perfil de cliente asociado a este usuario."
                });
            }

            try
            {
                bool eliminado = await _service.DeleteByCliente(
                    idCliente.Value, idProducto);

                if (!eliminado)
                    return NotFound("El producto no estaba en favoritos.");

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

        private async Task<int?> ObtenerIdClienteAsync()
        {
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(claim, out var userId))
                return null;

            var cliente = await _clienteService.GetForUser(userId);

            return cliente?.IdCliente;
        }
    }
}
