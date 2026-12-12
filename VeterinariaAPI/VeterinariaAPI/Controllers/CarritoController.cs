
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using VeterinariaAPI.DTOs.Carrito;
using VeterinariaAPI.DTOs.DetalleCarrito;
using VeterinariaAPI.Services;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CarritoController : ControllerBase
    {
        private readonly ICarritoService _service;
        private readonly IDetalleCarritoService _detalleService;

        public CarritoController(
            ICarritoService service,
            IDetalleCarritoService detalleService)
        {
            _service = service;
            _detalleService = detalleService;
        }

        [HttpGet]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> GetAll([FromQuery] string? orden = null)
        {
            var carritos = await _service.GetAll(orden);
            return Ok(carritos);
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> GetById(int id)
        {
            var carrito = await _service.GetById(id);

            if (carrito == null)
                return NotFound("No se encontró el carrito.");

            return Ok(carrito);
        }

        [HttpPost]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Create([FromBody] CarritoCreateDTO dto)
        {
            var nuevo = await _service.Create(dto);

            if (nuevo == null)
                return BadRequest(
                    "El cliente no existe o ya tiene un carrito.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = nuevo.IdCarrito },
                nuevo);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Update(
            int id, [FromBody] CarritoUpdateDTO dto)
        {
            var carrito = await _service.Update(id, dto);

            if (carrito == null)
                return BadRequest(
                    "El carrito o el cliente no existen, o el cliente ya tiene otro carrito.");

            return Ok(carrito);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var eliminado = await _service.Delete(id);

                if (!eliminado)
                    return NotFound("No se encontró el carrito a eliminar.");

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

        [HttpGet("mio")]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> GetMiCarrito()
        {
            var claim = User.FindFirstValue("IdCliente");

            if (!int.TryParse(claim, out var idCliente))
                return Unauthorized(
                    "La cuenta no está vinculada a un cliente.");

            var carrito = await _service.GetOrCreateByCliente(idCliente);

            if (carrito == null)
                return NotFound(
                    "No se encontró el cliente asociado a la cuenta.");

            return Ok(carrito);
        }

        [HttpPost("mio/productos")]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> AgregarProducto(
            [FromBody] DetalleCarritoClienteCreateDTO dto)
        {
            var claim = User.FindFirstValue("IdCliente");

            if (!int.TryParse(claim, out var idCliente))
                return Unauthorized("La cuenta no está vinculada a un cliente.");

            var carrito = await _service.GetOrCreateByCliente(idCliente);

            if (carrito == null)
                return NotFound("No se encontró el carrito del cliente.");

            var detalle = await _detalleService.AgregarProductoCliente(
                carrito.IdCarrito, dto);

            if (detalle == null)
                return BadRequest(
                    "No se pudo agregar el producto. Verifique que exista y que haya stock suficiente.");

            return Ok(detalle);
        }

        [HttpPut("mio/productos/{idProducto:int}")]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> ActualizarCantidad(
            int idProducto,
            [FromBody] DetalleCarritoCantidadDTO dto)
        {
            var claim = User.FindFirstValue("IdCliente");

            if (!int.TryParse(claim, out var idCliente))
                return Unauthorized("La cuenta no está vinculada a un cliente.");

            var detalle = await _detalleService.ActualizarCantidadCliente(
                idCliente, idProducto, dto.Cantidad);

            if (detalle == null)
                return BadRequest(
                    "No se pudo actualizar el producto. Verifique que pertenezca a su carrito y que haya stock suficiente.");

            return Ok(detalle);
        }

        [HttpDelete("mio/productos/{idProducto:int}")]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> EliminarProducto(int idProducto)
        {
            var claim = User.FindFirstValue("IdCliente");

            if (!int.TryParse(claim, out var idCliente))
                return Unauthorized("La cuenta no está vinculada a un cliente.");

            try
            {
                var eliminado = await _detalleService.EliminarProductoCliente(
                    idCliente, idProducto);

                if (!eliminado)
                    return NotFound(
                        "No se encontró ese producto en tu carrito.");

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
