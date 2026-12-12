using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.Cargo;
using VeterinariaAPI.Services;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrador")]
public class CargoController : ControllerBase
{
    private readonly ICargoService _service;
    public CargoController(ICargoService service) => _service = service;
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAll());
    [HttpGet("buscar")]
    public async Task<IActionResult> Buscar(
        [FromQuery] string? nombre = null,
        [FromQuery] bool? activo = null,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamano = 5)
    {
        try
        {
            var resultado = await _service.BuscarAsync(
                nombre,
                activo,
                pagina,
                tamano);

            return Ok(resultado);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var cargo = await _service.GetById(id);
        if (cargo == null) return NotFound();
        return Ok(cargo);
    }
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CargoCreateDTO dto)
    {
        try
        {
            var cargo = await _service.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = cargo.IdCargo }, cargo);
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
        catch (DbUpdateException) { return Conflict("No se pudo guardar el cargo. Verificá que no exista otro con el mismo nombre."); }
    }
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CargoUpdateDTO dto)
    {
        try
        {
            var cargo = await _service.Update(id, dto);
            if (cargo == null) return NotFound();
            return Ok(cargo);
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
    }
}
