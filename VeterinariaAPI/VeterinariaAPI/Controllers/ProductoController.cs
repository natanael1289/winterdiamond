using Microsoft.AspNetCore.Authorization; // <-- Necesario para [Authorize]
using Microsoft.AspNetCore.Mvc;
using System.IO;
using VeterinariaAPI.DTOs.Producto;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]    
    public class ProductoController : ControllerBase
    {
        private readonly ProductoService _service;
        private readonly UploadthingService _uploadthingService;

        public ProductoController(
    ProductoService service,
    UploadthingService uploadthingService)
        {
            _service = service;
            _uploadthingService = uploadthingService;
        }

        // Ver todos los productos: Accesible para cualquier usuario autenticado (Clientes, Recepcionistas, Veterinarios, Administradores)
        [HttpGet]
        [Authorize(Roles = "Recepcionista, Veterinario, Administrador")]
        public async Task<IActionResult> GetAll()
        {
            var productos = await _service.GetAll();
            return Ok(productos);
        }

        // Ver un producto por ID: Accesible para todos los roles
        [HttpGet("{id}")]
        [Authorize(Roles = "Recepcionista, Veterinario, Administrador")]
        public async Task<IActionResult> GetById(int id)
        {
            var producto = await _service.GetById(id);

            if (producto == null)
                return NotFound("El producto no existe.");

            return Ok(producto);
        }

        // CATÁLOGO PÚBLICO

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
                Disponible = p.Stock > 0,
                ImageUrl = p.ImageUrl
            }).ToList();

            return Ok(catalogo);
        }

        [HttpGet("publico/{id}")]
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
                Disponible = producto.Stock > 0,
                ImageUrl = producto.ImageUrl
            };

            return Ok(catalogo);
        }

        // Crear un producto: Tarea de Recepcionistas y Administradores
        [HttpPost]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Create(
            [FromBody] ProductoCreateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var nuevo = await _service.Create(dto);

            if (nuevo == null)
                return BadRequest("La categoría indicada no existe.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = nuevo.IdProducto },
                nuevo);
        }

        // Actualizar un producto: Exclusivo para Recepcionistas y Administradores
        [HttpPut("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Update(
            int id, [FromBody] ProductoUpdateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var producto = await _service.Update(id, dto);

            if (producto == null)
                return BadRequest(
                    "El producto no existe o la categoría indicada no existe.");

            return Ok(producto);
        }

        // Eliminar un producto: Reservado estrictamente para el Administrador
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminado = await _service.Delete(id);

            if (!eliminado)
                return NotFound("No se encontró el producto a eliminar.");

            return NoContent();
        }

        [HttpPost("{id:int}/imagen")]
        [Consumes("multipart/form-data")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> UploadImage(
    int id,
    [FromForm] IFormFile file)
        {
            // Comprobar que exista el producto.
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
                return BadRequest("Solo se permiten imágenes JPG, PNG y WEBP.");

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
                return StatusCode(502, "Error al comunicarse con UploadThing.");
            }
            catch (Exception)
            {
                return StatusCode(500, "Error al subir la imagen.");
            }
        }
    }
}