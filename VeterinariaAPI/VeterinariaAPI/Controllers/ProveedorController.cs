using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.Proveedor;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProveedorController : ControllerBase
    {
        private readonly ProveedorService _service;

        public ProveedorController(ProveedorService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> GetAll()
        {
            var proveedores = await _service.GetAll();
            return Ok(proveedores);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> GetById(int id)
        {
            var proveedor = await _service.GetById(id);

            if (proveedor == null)
                return NotFound("No se encontró el proveedor.");

            return Ok(proveedor);
        }

        [HttpPost]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Create(
            [FromBody] ProveedorCreateDTO dto)
        {
            var nuevo = await _service.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = nuevo.IdProveedor },
                nuevo);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Update(
            int id, [FromBody] ProveedorUpdateDTO dto)
        {
            var proveedor = await _service.Update(id, dto);

            if (proveedor == null)
                return NotFound("No se encontró el proveedor a actualizar.");

            return Ok(proveedor);
        }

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