using Microsoft.AspNetCore.Authorization; // <-- Necesario para usar [Authorize]
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using VeterinariaAPI.DTOs.Consulta;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Exige que cualquier petición a este controlador tenga un token JWT válido
    public class ConsultaController : ControllerBase
    {
        private readonly ConsultaService _service;
        private readonly ClienteService _clienteService;

        public ConsultaController(
            ConsultaService service,
            ClienteService clienteService)
        {
            _service = service;
            _clienteService = clienteService;
        }

        // Ver todas las consultas: Permitido para Veterinarios, Administradores y Recepcionistas
        [HttpGet]
        [Authorize(Roles = "Veterinario, Administrador, Recepcionista")]
        public async Task<IActionResult> GetAll()
        {
            var consultas = await _service.GetAll();
            return Ok(consultas);
        }

        // Ver las consultas del cliente autenticado (a traves de sus mascotas)
        [HttpGet("mis-consultas")]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> GetMisConsultas()
        {
            var idCliente = await ObtenerIdClienteAsync();

            if (idCliente == null)
            {
                return NotFound(new
                {
                    mensaje = "No hay un perfil de cliente asociado a este usuario."
                });
            }

            var consultas = await _service.GetByCliente(idCliente.Value);

            return Ok(consultas);
        }

        // Ver una consulta por ID
        [HttpGet("{id}")]
        [Authorize(Roles = "Veterinario, Administrador, Recepcionista")]
        public async Task<IActionResult> GetById(int id)
        {
            var consulta = await _service.GetById(id);

            if (consulta == null)
                return NotFound("La consulta no existe.");

            return Ok(consulta);
        }

        // Crear una consulta: Tarea exclusiva del Veterinario o Administrador
        [HttpPost]
        [Authorize(Roles = "Veterinario, Administrador, Recepcionista")]
        public async Task<IActionResult> Create(
            [FromBody] ConsultaCreateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var nuevaConsulta = await _service.Create(dto);

            if (nuevaConsulta == null)
                return BadRequest(
                    "La mascota, el veterinario, el tipo de consulta o el turno no existen."
                );

            return CreatedAtAction(
                nameof(GetById),
                new { id = nuevaConsulta.IdConsulta },
                nuevaConsulta
            );
        }

        // Actualizar una consulta: También exclusivo para Veterinarios y Administradores
        [HttpPut("{id}")]
        [Authorize(Roles = "Veterinario, Administrador, Recepcionista")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] ConsultaUpdateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var consulta = await _service.Update(id, dto);

            if (consulta == null)
                return BadRequest(
                    "La consulta no existe, o alguna de las relaciones indicadas no existe."
                );

            return Ok(consulta);
        }

        // Eliminar una consulta: Generalmente reservado únicamente para el Administrador
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador, Veterinario, Recepcionista")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var eliminado = await _service.Delete(id);

                if (!eliminado)
                    return NotFound("No se pudo encontrar la consulta a eliminar.");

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