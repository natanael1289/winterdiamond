
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using VeterinariaAPI.DTOs.Carrito;
using VeterinariaAPI.DTOs.DetalleCarrito;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CarritoController : ControllerBase
    {
        private readonly CarritoService _service;
        private readonly DetalleCarritoService _detalleService;

        public CarritoController(
            CarritoService service,
            DetalleCarritoService detalleService)
        {
            _service = service;
            _detalleService = detalleService;
        }

        // Ver todos los carritos: Administradores y Recepcionistas.
        [HttpGet]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> GetAll([FromQuery] string? orden = null)
        {
            var carritos = await _service.GetAll(orden);
            return Ok(carritos);
        }

        // Consultar un carrito por ID: solamente personal autorizado.
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> GetById(int id)
        {
            var carrito = await _service.GetById(id);

            if (carrito == null)
                return NotFound("No se encontró el carrito.");

            return Ok(carrito);
        }

        // Crear carritos manualmente: solamente personal autorizado.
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

        // Actualizar carritos: solamente personal autorizado.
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

        // Eliminar carritos: solamente Administradores.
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

        // Obtener el carrito del cliente autenticado.
        // Si no existe, se crea automáticamente.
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

        // Agregar un producto al carrito del cliente autenticado.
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

        // Modificar la cantidad de un producto del carrito.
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

        // Eliminar un producto del carrito.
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
