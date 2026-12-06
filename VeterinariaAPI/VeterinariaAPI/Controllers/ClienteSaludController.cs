using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using VeterinariaAPI.DTOs.Turno;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers;

[ApiController]
[Route("api")]
[Authorize(Roles = "Cliente")]
public class ClienteSaludController : ControllerBase
{
    private readonly ClienteSaludService _service;
    private readonly ClienteService _clientes;

    public ClienteSaludController(ClienteSaludService service, ClienteService clientes)
    {
        _service = service;
        _clientes = clientes;
    }

    // La identidad proviene del JWT; nunca de un IdCliente enviado por el navegador.
    private async Task<IActionResult> ConCliente(Func<int, Task<IActionResult>> accion)
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(claim, out var userId))
            return Unauthorized();

        var cliente = await _clientes.GetForUser(userId);
        if (cliente is null)
            return NotFound(new { mensaje = "No hay un perfil de cliente asociado a este usuario." });

        return await accion(cliente.IdCliente);
    }

    [HttpGet("Turno/mis-turnos")]
    public Task<IActionResult> GetMisTurnos() =>
        ConCliente(async id => Ok(await _service.GetTurnos(id)));

    [HttpGet("Vacunacion/mis-vacunaciones")]
    public Task<IActionResult> GetMisVacunaciones() =>
        ConCliente(async id => Ok(await _service.GetVacunaciones(id)));

    [HttpGet("Receta/mis-recetas")]
    public Task<IActionResult> GetMisRecetas() =>
        ConCliente(async id => Ok(await _service.GetRecetas(id)));

    [HttpGet("Receta/{idReceta:int}/mis-detalles")]
    public Task<IActionResult> GetMisDetalles(int idReceta) =>
        ConCliente(async id =>
        {
            var detalles = await _service.GetDetalles(id, idReceta);
            if (detalles is null)
                return NotFound(new { mensaje = "Receta no encontrada." });
            return Ok(detalles);
        });

    [HttpGet("Turno/veterinarios-cliente")]
    public Task<IActionResult> GetVeterinarios() =>
        ConCliente(async _ => Ok(await _service.GetVeterinarios()));

    [HttpGet("Turno/servicios-cliente")]
    public Task<IActionResult> GetServicios() =>
        ConCliente(async _ => Ok(await _service.GetServicios()));

    [HttpPost("Turno/mi-turno")]
    public Task<IActionResult> SolicitarTurno([FromBody] TurnoClienteCreateDTO dto) =>
        ConCliente(async id =>
        {
            var resultado = await _service.Solicitar(id, dto);
            if (resultado.Turno is not null)
                return StatusCode(201, resultado.Turno);
            return StatusCode(resultado.Estado, new { mensaje = resultado.Mensaje });
        });

    [HttpPut("Turno/mi-turno/{id:int}/cancelar")]
    public Task<IActionResult> CancelarTurno(int id) =>
        ConCliente(async idCliente =>
        {
            var resultado = await _service.Cancelar(idCliente, id);
            if (resultado.Turno is not null)
                return Ok(resultado.Turno);
            return StatusCode(resultado.Estado, new { mensaje = resultado.Mensaje });
        });
}
