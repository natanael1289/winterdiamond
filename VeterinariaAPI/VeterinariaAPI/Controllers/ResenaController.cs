using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using VeterinariaAPI.DTOs.Resena;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ResenaController : ControllerBase
    {
        private readonly ResenaService _service;
        private readonly ClienteService _clienteService;

        public ResenaController(
            ResenaService service,
            ClienteService clienteService)
        {
            _service = service;
            _clienteService = clienteService;
        }

        // Ver todas las resenas (personal y clientes)
        [HttpGet]
        [Authorize(Roles = "Cliente, Veterinario, Recepcionista, Administrador")]
        public ActionResult<List<ResenaResponseDTO>> GetAll()
        {
            return Ok(_service.GetAll());
        }

        // Ver las resenas publicas mas recientes (sin autenticacion)
        [HttpGet("publicas")]
        [AllowAnonymous]
        public ActionResult<List<ResenaResponseDTO>> GetPublicas(
            [FromQuery] int cantidad = 6)
        {
            if (cantidad < 1)
                cantidad = 1;

            if (cantidad > 50)
                cantidad = 50;

            return Ok(_service.GetPublicas(cantidad));
        }

        // Ver las resenas del cliente autenticado
        [HttpGet("mias")]
        [Authorize(Roles = "Cliente")]
        public async Task<ActionResult<List<ResenaResponseDTO>>> GetMias()
        {
            var idCliente = await ObtenerIdClienteAsync();

            if (idCliente == null)
            {
                return NotFound(new
                {
                    mensaje = "No hay un perfil de cliente asociado a este usuario."
                });
            }

            return Ok(_service.GetByCliente(idCliente.Value));
        }

        // Ver una resena por ID
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Cliente, Veterinario, Recepcionista, Administrador")]
        public ActionResult<ResenaResponseDTO> GetById(int id)
        {
            var resena = _service.GetById(id);

            if (resena == null)
                return NotFound(new { mensaje = "Resena no encontrada." });

            return Ok(resena);
        }

        // Crear una resena (uso interno / soporte)
        [HttpPost]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public ActionResult<ResenaResponseDTO> Create(
            [FromBody] ResenaCreateDTO dto)
        {
            if (!_service.ReferenciasValidas(
                dto.IdCliente, dto.IdServicioMascota, dto.IdConsulta))
            {
                return BadRequest(new
                {
                    mensaje = "El cliente o la referencia no existen, o debe indicarse una sola consulta o servicio."
                });
            }

            var resena = _service.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = resena.IdResena },
                resena
            );
        }

        // Crear una resena asociada al cliente autenticado
        [HttpPost("mi-resena")]
        [Authorize(Roles = "Cliente")]
        public async Task<ActionResult<ResenaResponseDTO>> CreateMia(
            [FromBody] ResenaClienteCreateDTO dto)
        {
            var idCliente = await ObtenerIdClienteAsync();

            if (idCliente == null)
            {
                return NotFound(new
                {
                    mensaje = "No hay un perfil de cliente asociado a este usuario."
                });
            }

            var resena = _service.CreateForCliente(idCliente.Value, dto);

            if (resena == null)
            {
                return BadRequest(new
                {
                    mensaje = "La referencia no existe, no te pertenece, o ya tiene una resena. Indica una sola consulta o servicio."
                });
            }

            return CreatedAtAction(
                nameof(GetById),
                new { id = resena.IdResena },
                resena
            );
        }

        // Actualizar una resena (uso interno / moderacion)
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public ActionResult<ResenaResponseDTO> Update(
            int id, [FromBody] ResenaUpdateDTO dto)
        {
            if (_service.GetById(id) == null)
                return NotFound(new { mensaje = "Resena no encontrada." });

            if (!_service.ReferenciasValidas(
                dto.IdCliente, dto.IdServicioMascota, dto.IdConsulta))
            {
                return BadRequest(new
                {
                    mensaje = "El cliente o la referencia no existen, o debe indicarse una sola consulta o servicio."
                });
            }

            var resena = _service.Update(id, dto);

            return Ok(resena);
        }

        // Actualizar una resena propia del cliente autenticado
        [HttpPut("mia/{id:int}")]
        [Authorize(Roles = "Cliente")]
        public async Task<ActionResult<ResenaResponseDTO>> UpdateMia(
            int id, [FromBody] ResenaClienteUpdateDTO dto)
        {
            var idCliente = await ObtenerIdClienteAsync();

            if (idCliente == null)
            {
                return NotFound(new
                {
                    mensaje = "No hay un perfil de cliente asociado a este usuario."
                });
            }

            var existente = _service.GetById(id);

            if (existente == null || existente.IdCliente != idCliente.Value)
                return NotFound(new { mensaje = "Resena no encontrada." });

            var resena = _service.UpdateForCliente(id, idCliente.Value, dto);

            if (resena == null)
            {
                return BadRequest(new
                {
                    mensaje = "La referencia no existe, no te pertenece, o ya tiene otra resena. Indica una sola consulta o servicio."
                });
            }

            return Ok(resena);
        }

        // Eliminar una resena (moderacion)
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public IActionResult Delete(int id)
        {
            var resena = _service.GetById(id);

            if (resena == null)
                return NotFound(new { mensaje = "Resena no encontrada." });

            try
            {
                _service.Delete(id);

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

        // Eliminar una resena propia del cliente autenticado
        [HttpDelete("mia/{id:int}")]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> DeleteMia(int id)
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
                if (!_service.DeleteForCliente(id, idCliente.Value))
                    return NotFound(new { mensaje = "Resena no encontrada." });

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
