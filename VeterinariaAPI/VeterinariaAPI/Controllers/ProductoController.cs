using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;
using VeterinariaAPI.DTOs.Producto;
using VeterinariaAPI.Services;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductoController : ControllerBase
    {
        private readonly IProductoService _service;
        private readonly IUploadthingService _uploadthingService;

        public ProductoController(
            IProductoService service,
            IUploadthingService uploadthingService)
        {
            _service = service;
            _uploadthingService = uploadthingService;
        }


        [HttpGet]
        [Authorize(Roles = "Recepcionista, Veterinario, Administrador")]
        public async Task<IActionResult> GetAll()
        {
            var productos = await _service.GetAll();

            return Ok(productos);
        }

        [HttpGet("buscar")]
        [Authorize(Roles = "Recepcionista, Veterinario, Administrador")]
        public async Task<IActionResult> Buscar(
            [FromQuery] string? nombre = null,
            [FromQuery] string? categoria = null,
            [FromQuery] int pagina = 1,
            [FromQuery] int tamano = 5)
        {
            try
            {
                var resultado = await _service.BuscarAsync(
                    nombre,
                    categoria,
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
        [Authorize(Roles = "Recepcionista, Veterinario, Administrador")]
        public async Task<IActionResult> GetById(int id)
        {
            var producto = await _service.GetById(id);

            if (producto == null)
                return NotFound("El producto no existe.");

            return Ok(producto);
        }

        [HttpGet("inventario")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> GetInventario()
        {
            var inventario = await _service.GetInventario();

            return Ok(inventario);
        }


        [HttpGet("publico")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllPublico()
        {
            var productos = await _service.GetAll();

            var catalogo = productos.Select(p => new ProductoCatalogoDTO
            {
                IdProducto = p.IdProducto,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                PrecioVenta = p.PrecioVenta,
                NombreCategoria = p.NombreCategoria,

                Stock = p.Stock,

                Disponible = p.Stock > 0,

                ImageUrl = p.ImageUrl

            }).ToList();

            return Ok(catalogo);
        }

        [HttpGet("publico/{id:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetByIdPublico(int id)
        {
            var producto = await _service.GetById(id);

            if (producto == null)
                return NotFound("El producto no existe.");

            var catalogo = new ProductoCatalogoDTO
            {
                IdProducto = producto.IdProducto,
                Nombre = producto.Nombre,
                Descripcion = producto.Descripcion,
                PrecioVenta = producto.PrecioVenta,
                NombreCategoria = producto.NombreCategoria,

                Stock = producto.Stock,

                Disponible = producto.Stock > 0,

                ImageUrl = producto.ImageUrl
            };

            return Ok(catalogo);
        }


        [HttpPost]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Create(
            [FromBody] ProductoCreateDTO dto)
        {
            var nuevo = await _service.Create(dto);

            if (nuevo == null)
                return BadRequest("La categoría indicada no existe.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = nuevo.IdProducto },
                nuevo);
        }


        [HttpPut("{id:int}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] ProductoUpdateDTO dto)
        {
            var producto = await _service.Update(id, dto);

            if (producto == null)
            {
                return BadRequest(
                    "El producto no existe o la categoría indicada no existe.");
            }

            return Ok(producto);
        }


        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var eliminado = await _service.Delete(id);

                if (!eliminado)
                    return NotFound("No se encontró el producto a eliminar.");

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


        [HttpPost("{id:int}/imagen")]
        [Consumes("multipart/form-data")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> UploadImage(
            int id,
            [FromForm] IFormFile file)
        {
            var producto = await _service.GetById(id);

            if (producto == null)
                return NotFound("No se encontró el producto.");

            if (file == null || file.Length == 0)
                return BadRequest("Debe seleccionar una imagen.");

            if (file.Length > 5 * 1024 * 1024)
                return BadRequest("La imagen no puede superar los 5 MB.");

            string[] tiposPermitidos =
            {
                "image/jpeg",
                "image/png",
                "image/webp"
            };

            if (!tiposPermitidos.Contains(file.ContentType))
            {
                return BadRequest(
                    "Solo se permiten imágenes JPG, PNG y WEBP.");
            }

            if (string.IsNullOrWhiteSpace(file.FileName))
                return BadRequest("El archivo debe tener un nombre válido.");

            try
            {
                using var stream = file.OpenReadStream();

                var resultado = await _uploadthingService.UploadAsync(
                    stream,
                    Path.GetFileName(file.FileName),
                    file.ContentType,
                    file.Length
                );

                var actualizado = await _service.UpdateImage(
                    id,
                    resultado.Url,
                    resultado.Key
                );

                if (!actualizado)
                    return NotFound("No se encontró el producto.");

                return Ok(new
                {
                    Message = "Imagen subida correctamente",
                    ImageUrl = resultado.Url,
                    ImageKey = resultado.Key
                });
            }
            catch (HttpRequestException)
            {
                return StatusCode(
                    502,
                    "Error al comunicarse con UploadThing.");
            }
            catch (Exception)
            {
                return StatusCode(
                    500,
                    "Error al subir la imagen.");
            }
        }
    }
}
