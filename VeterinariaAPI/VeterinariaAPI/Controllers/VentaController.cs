using Microsoft.AspNetCore.Authorization; // <-- Necesario para [Authorize]
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.DTOs.Venta;
using VeterinariaAPI.Services;
using System.Security.Claims;

namespace VeterinariaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Exige que cualquier petición tenga un token JWT válido por defecto
    public class VentaController : ControllerBase
    {
        private readonly VentaService _service;

        public VentaController(VentaService service)
        {
            _service = service;
        }

        // Ver todas las ventas: Accesible para Administradores y Recepcionistas
        [HttpGet]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<List<VentaResponseDTO>>> GetAll()
        {
            var ventas = await _service.GetAll();
            return Ok(ventas);
        }

        // Ver una venta específica por ID
        [HttpGet("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<ActionResult<VentaResponseDTO>> GetById(int id)
        {
            var venta = await _service.GetById(id);

            if (venta == null)
                return NotFound("No se encontró la venta.");

            return Ok(venta);
        }

        // Registrar una venta: Tarea principal de Recepcionistas y Administradores en caja
        //[HttpPost]
        //[Authorize(Roles = "Recepcionista, Administrador")]
        //public async Task<ActionResult<VentaResponseDTO>> Create(
        //    [FromBody] VentaCreateDTO dto) // <-- Se añade [FromBody] explícitamente
        //{
        //    var venta = await _service.Create(dto);

        //    if (venta == null)
        //        return BadRequest(
        //            "El empleado o el cliente indicado no existen.");

        //    return CreatedAtAction(
        //        nameof(GetById),
        //        new { id = venta.IdVenta },
        //        venta);
        //}

        // Actualizar una venta: Exclusivo para Recepcionistas y Administradores
        //[HttpPut("{id}")]
        //[Authorize(Roles = "Recepcionista, Administrador")]
        //public async Task<ActionResult<VentaResponseDTO>> Update(
        //    int id, [FromBody] VentaUpdateDTO dto) // <-- Se añade [FromBody] explícitamente
        //{
        //    var venta = await _service.Update(id, dto);

        //    if (venta == null)
        //        return BadRequest(
        //            "No se encontró la venta, el empleado o el cliente indicado.");

        //    return Ok(venta);
        //}

        // Eliminar o anular una venta: Reservado estrictamente para el Administrador por seguridad contable
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                bool eliminado = await _service.Delete(id);

                if (!eliminado)
                    return NotFound("No se encontró la venta.");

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

        [HttpPost("comprar")]
        [Authorize(Roles = "Cliente")]
        public async Task<ActionResult<VentaResponseDTO>> Comprar()
        {
            var idClienteClaim = User.FindFirstValue("IdCliente");

            if (!int.TryParse(idClienteClaim, out int idCliente))
                return Unauthorized("No se pudo identificar al cliente.");

            try
            {
                var venta = await _service.Comprar(idCliente);

                return Ok(venta);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}