using Microsoft.AspNetCore.Authorization; // <-- Necesario para [Authorize]
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.Proveedor;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Exige que cualquier petición tenga un token JWT válido por defecto
    public class ProveedorController : ControllerBase
    {
        private readonly ProveedorService _service;

        public ProveedorController(ProveedorService service)
        {
            _service = service;
        }

        // Ver todos los proveedores: Tarea interna para Recepcionistas y Administradores
        [HttpGet]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> GetAll()
        {
            var proveedores = await _service.GetAll();
            return Ok(proveedores);
        }

        // Ver un proveedor por ID
        [HttpGet("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> GetById(int id)
        {
            var proveedor = await _service.GetById(id);

            if (proveedor == null)
                return NotFound("No se encontró el proveedor.");

            return Ok(proveedor);
        }

        // Registrar un proveedor: Permitido para Recepcionistas y Administradores
        [HttpPost]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Create(
            [FromBody] ProveedorCreateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var nuevo = await _service.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = nuevo.IdProveedor },
                nuevo);
        }

        // Actualizar un proveedor: Exclusivo para Recepcionistas y Administradores
        [HttpPut("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Update(
            int id, [FromBody] ProveedorUpdateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var proveedor = await _service.Update(id, dto);

            if (proveedor == null)
                return NotFound("No se encontró el proveedor a actualizar.");

            return Ok(proveedor);
        }

        // Eliminar un proveedor: Reservado estrictamente para el Administrador por seguridad comercial y de inventario
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var eliminado = await _service.Delete(id);

                if (!eliminado)
                    return NotFound("No se encontró el proveedor a eliminar.");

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
}