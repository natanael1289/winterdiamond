using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.Empleado;
using VeterinariaAPI.Services;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmpleadoController : ControllerBase
{
    private readonly IEmpleadoService _service;
    public EmpleadoController(IEmpleadoService service) => _service = service;

    [HttpGet]
    [Authorize(Roles = "Recepcionista, Administrador")]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAll());

    [HttpGet("buscar")]
    [Authorize(Roles = "Recepcionista, Administrador")]
    public async Task<IActionResult> Buscar(
        [FromQuery] string? nombre = null,
        [FromQuery] string? cargo = null,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamano = 5)
    {
        try
        {
            var resultado = await _service.BuscarAsync(
                nombre,
                cargo,
                pagina,
                tamano);

            return Ok(resultado);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Recepcionista, Administrador")]
    public async Task<IActionResult> GetById(int id)
    {
        var empleado = await _service.GetById(id);
        if (empleado == null) return NotFound("No se encontró el empleado.");
        return Ok(empleado);
    }

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Create([FromBody] EmpleadoCreateDTO dto)
    {
        try
        {
            var empleado = await _service.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = empleado.IdEmpleado }, empleado);
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
    }

    [HttpPost("con-perfil")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> CreateConPerfil([FromBody] EmpleadoConPerfilCreateDTO dto)
    {
        try
        {
            var empleado = await _service.CreateConPerfil(dto);
            return CreatedAtAction(nameof(GetById), new { id = empleado.IdEmpleado }, empleado);
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Update(int id, [FromBody] EmpleadoConPerfilUpdateDTO dto)
    {
        try
        {
            var empleado = await _service.UpdateConPerfil(id, dto);
            if (empleado == null) return NotFound("No se encontró el empleado a actualizar.");
            return Ok(empleado);
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            if (!await _service.Delete(id))
                return NotFound("No se encontró el empleado a eliminar.");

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
