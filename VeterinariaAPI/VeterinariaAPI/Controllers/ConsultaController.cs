using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using VeterinariaAPI.DTOs.Consulta;
using VeterinariaAPI.Services;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ConsultaController : ControllerBase
    {
        private readonly IConsultaService _service;
        private readonly IClienteService _clienteService;

        public ConsultaController(
            IConsultaService service,
            IClienteService clienteService)
        {
            _service = service;
            _clienteService = clienteService;
        }

        [HttpGet]
        [Authorize(Roles = "Veterinario, Administrador, Recepcionista")]
        public async Task<IActionResult> GetAll()
        {
            var consultas = await _service.GetAll();
            return Ok(consultas);
        }

        [HttpGet("buscar")]
        [Authorize(Roles = "Veterinario, Administrador, Recepcionista")]
        public async Task<IActionResult> Buscar(
            [FromQuery] string? nombre = null,
            [FromQuery] int? idTipoConsulta = null,
            [FromQuery] DateTime? fecha = null,
            [FromQuery] int? idVeterinario = null,
            [FromQuery] int? idMascota = null,
            [FromQuery] int pagina = 1,
            [FromQuery] int tamano = 5)
        {
            try
            {
                var resultado = await _service.BuscarAsync(
                    nombre,
                    idTipoConsulta,
                    fecha,
                    idVeterinario,
                    idMascota,
                    pagina,
                    tamano);

                return Ok(resultado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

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

        [HttpGet("{id}")]
        [Authorize(Roles = "Veterinario, Administrador, Recepcionista")]
        public async Task<IActionResult> GetById(int id)
        {
            var consulta = await _service.GetById(id);

            if (consulta == null)
                return NotFound("La consulta no existe.");

            return Ok(consulta);
        }

        [HttpPost]
        [Authorize(Roles = "Veterinario, Administrador, Recepcionista")]
        public async Task<IActionResult> Create(
            [FromBody] ConsultaCreateDTO dto)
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

        [HttpPut("{id}")]
        [Authorize(Roles = "Veterinario, Administrador, Recepcionista")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] ConsultaUpdateDTO dto)
        {
            var consulta = await _service.Update(id, dto);

            if (consulta == null)
                return BadRequest(
                    "La consulta no existe, o alguna de las relaciones indicadas no existe."
                );

            return Ok(consulta);
        }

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
