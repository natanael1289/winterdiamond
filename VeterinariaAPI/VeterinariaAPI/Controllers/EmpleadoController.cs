using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.Empleado;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmpleadoController : ControllerBase
{
    private readonly EmpleadoService _service;
    public EmpleadoController(EmpleadoService service) => _service = service;

    [HttpGet]
    [Authorize(Roles = "Recepcionista, Administrador")]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAll());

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
