
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using VeterinariaAPI.DTOs.ServicioMascota;
using VeterinariaAPI.Services;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicioMascotaController : ControllerBase
{
    private readonly IServicioMascotaService _service;
    private readonly IClienteService _clienteService;

    public ServicioMascotaController(
        IServicioMascotaService service,
        IClienteService clienteService)
    {
        _service = service;
        _clienteService = clienteService;
    }

    [HttpGet]
    public ActionResult<List<ServicioMascotaResponseDTO>> GetAll()
    {
        return Ok(_service.GetAll());
    }

    [HttpGet("buscar")]
    public async Task<IActionResult> Buscar(
        [FromQuery] string? nombre = null,
        [FromQuery] int? idMascota = null,
        [FromQuery] int? idServicio = null,
        [FromQuery] int? idEmpleado = null,
        [FromQuery] DateTime? fechaDesde = null,
        [FromQuery] DateTime? fechaHasta = null,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamano = 5)
    {
        try
        {
            var resultado = await _service.BuscarAsync(
                nombre,
                idMascota,
                idServicio,
                idEmpleado,
                fechaDesde,
                fechaHasta,
                pagina,
                tamano);

            return Ok(resultado);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("mis-servicios")]
    [Authorize(Roles = "Cliente")]
    public async Task<ActionResult<List<ServicioMascotaResponseDTO>>> GetMisServicios()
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

    [HttpGet("{id}")]
    public ActionResult<ServicioMascotaResponseDTO> GetById(int id)
    {
        var registro = _service.GetById(id);

        if (registro == null)
            return NotFound(new { mensaje = "Registro no encontrado." });

        return Ok(registro);
    }

    [HttpPost]
    public ActionResult<ServicioMascotaResponseDTO> Create(
        ServicioMascotaCreateDTO dto)
    {
        if (!_service.ReferenciasValidas(
            dto.IdMascota, dto.IdServicio, dto.IdEmpleado))
        {
            return BadRequest(new
            {
                mensaje = "La mascota, el servicio o el empleado no existen."
            });
        }

        var registro = _service.Create(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = registro.IdServicioMascota },
            registro
        );
    }

    [HttpPut("{id}")]
    public ActionResult<ServicioMascotaResponseDTO> Update(
        int id, ServicioMascotaUpdateDTO dto)
    {
        if (_service.GetById(id) == null)
            return NotFound(new { mensaje = "Registro no encontrado." });

        if (!_service.ReferenciasValidas(
            dto.IdMascota, dto.IdServicio, dto.IdEmpleado))
        {
            return BadRequest(new
            {
                mensaje = "La mascota, el servicio o el empleado no existen."
            });
        }

        var registro = _service.Update(id, dto);

        return Ok(registro);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        if (_service.GetById(id) == null)
            return NotFound(new { mensaje = "Registro no encontrado." });

        if (_service.TieneResenas(id))
        {
            return Conflict(new
            {
                mensaje = "Este dato no se puede borrar porque tiene registros asociados."
            });
        }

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

    private async Task<int?> ObtenerIdClienteAsync()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(claim, out var userId))
            return null;

        var cliente = await _clienteService.GetForUser(userId);

        return cliente?.IdCliente;
    }
}
