using Microsoft.AspNetCore.Authorization; // <-- Necesario para [Authorize]
using Microsoft.AspNetCore.Mvc;
using VeterinariaAPI.DTOs.Empleado;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Exige que cualquier petición tenga un token JWT válido por defecto
    public class EmpleadoController : ControllerBase
    {
        private readonly EmpleadoService _service;

        public EmpleadoController(EmpleadoService service)
        {
            _service = service;
        }

        // Ver todos los empleados: Accesible para Recepcionistas y Administradores
        [HttpGet]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> GetAll()
        {
            var empleados = await _service.GetAll();

            return Ok(empleados);
        }

        // Ver un empleado por ID
        [HttpGet("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> GetById(int id)
        {
            var empleado = await _service.GetById(id);

            if (empleado == null)
                return NotFound("No se encontró el empleado.");

            return Ok(empleado);
        }

        // Crear un empleado: Exclusivo para el Administrador (Gestión de Personal / RRHH)
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create([FromBody] EmpleadoCreateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var nuevoEmpleado = await _service.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = nuevoEmpleado.IdEmpleado },
                nuevoEmpleado
            );
        }

        [HttpPost("con-perfil")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> CreateConPerfil(
    [FromBody] EmpleadoConPerfilCreateDTO dto)
        {
            var nuevoEmpleado = await _service.CreateConPerfil(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = nuevoEmpleado.IdEmpleado },
                nuevoEmpleado
            );
        }

        // Actualizar un empleado: Exclusivo para el Administrador
        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Update(
    int id,
    [FromBody] EmpleadoConPerfilUpdateDTO dto)
        {
            var empleado = await _service.UpdateConPerfil(id, dto);

            if (empleado == null)
                return NotFound("No se encontró el empleado a actualizar.");

            return Ok(empleado);
        }

        // Eliminar un empleado: Exclusivo para el Administrador
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminado = await _service.Delete(id);

            if (!eliminado)
                return NotFound("No se encontró el empleado a eliminar.");

            return NoContent();
        }
    }
}