
using Microsoft.AspNetCore.Mvc;
using VeterinariaAPI.DTOs.ServicioMascota;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicioMascotaController : ControllerBase
{
    private readonly ServicioMascotaService _service;

    public ServicioMascotaController(ServicioMascotaService service)
    {
        _service = service;
    }

    [HttpGet]
    public ActionResult<List<ServicioMascotaResponseDTO>> GetAll()
    {
        return Ok(_service.GetAll());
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
                mensaje = "No se puede eliminar el registro porque tiene reseñas asociadas."
            });
        }

        _service.Delete(id);

        return NoContent();
    }
}
