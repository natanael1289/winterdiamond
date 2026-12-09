using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using VeterinariaAPI.DTOs.Usuario;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsuarioController : ControllerBase
    {
        private readonly UsuarioService _service;

        public UsuarioController(UsuarioService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public ActionResult<List<UsuarioResponseDTO>> GetAll()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public ActionResult<UsuarioResponseDTO> GetById(int id)
        {
            var usuario = _service.GetById(id);

            if (usuario == null)
                return NotFound("No se encontró el usuario.");

            return Ok(usuario);
        }

        [HttpGet("me")]
        [Authorize(Roles = "Cliente, Veterinario, Recepcionista, Administrador")]
        public ActionResult<UsuarioResponseDTO> GetMe()
        {
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(claim, out var idUsuario))
                return Unauthorized();

            var usuario = _service.GetById(idUsuario);

            if (usuario == null)
                return NotFound("No se encontró el perfil del usuario.");

            return Ok(usuario);
        }

        [HttpPost]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public ActionResult<UsuarioResponseDTO> Create([FromBody] UsuarioCreateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            // Solo un administrador puede crear otra cuenta de administrador.
            if (string.Equals(dto.Rol, "Administrador", StringComparison.OrdinalIgnoreCase) &&
                !User.IsInRole("Administrador"))
            {
                return Forbid();
            }

            try
            {
                var usuario = _service.Create(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = usuario.IdUsuario },
                    usuario);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id}/vincular-cliente")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public IActionResult VincularCliente(
    int id,
    [FromBody] VincularClienteDTO dto)
        {
            try
            {
                var vinculado = _service.VincularCliente(id, dto.IdCliente);

                if (!vinculado)
                    return NotFound("No se encontró el usuario.");

                return Ok(new
                {
                    mensaje = "La cuenta se vinculó correctamente con el cliente."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public ActionResult<UsuarioResponseDTO> Update(
            int id, [FromBody] UsuarioUpdateDTO dto)
        {
            try
            {
                var usuario = _service.Update(id, dto);

                if (usuario == null)
                    return NotFound("No se encontró el usuario a actualizar.");

                return Ok(usuario);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id}/rol")]
        [Authorize(Roles = "Administrador")]
        public ActionResult<UsuarioResponseDTO> CambiarRol(
            int id,
            [FromBody] CambiarRolDTO dto)
        {
            try
            {
                var usuario = _service.CambiarRol(id, dto.Rol);

                if (usuario == null)
                {
                    return NotFound(new
                    {
                        mensaje = "No se encontró el usuario."
                    });
                }

                return Ok(usuario);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    mensaje = ex.Message
                });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public IActionResult Delete(int id)
        {
            try
            {
                if (!_service.Delete(id))
                    return NotFound("No se encontró el usuario a eliminar.");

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

        [HttpPost("Login")]
        [AllowAnonymous]
        public ActionResult<LoginResponseDTO> Login([FromBody] LoginDTO dto)
        {
            var respuesta = _service.Login(dto);

            if (respuesta == null)
            {
                return Unauthorized(new
                {
                    mensaje = "Usuario o contraseña incorrectos, o cuenta inactiva."
                });
            }

            return Ok(respuesta);
        }

        [HttpPost("registro")]
        [AllowAnonymous]
        public ActionResult<UsuarioResponseDTO> RegistrarCliente(
            [FromBody] UsuarioCreateDTO dto)
        {
            if (!string.Equals(dto.Rol, "Cliente", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new
                {
                    mensaje = "Solo se pueden registrar usuarios con rol Cliente."
                });
            }

            dto.Rol = "Cliente";
            dto.IdCliente = null;
            dto.IdEmpleado = null;

            try
            {
                var usuario = _service.Create(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = usuario.IdUsuario },
                    usuario);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}