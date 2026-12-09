using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

        // ==================================================
        // ADMINISTRACIÓN DE PRODUCTOS
        // ==================================================

        // Obtener todos los productos para el personal autorizado.
        [HttpGet]
        [Authorize(Roles = "Recepcionista, Veterinario, Administrador")]
        public async Task<IActionResult> GetAll()
        {
            var productos = await _service.GetAll();

            return Ok(productos);
        }

        // Obtener un producto por su identificador.
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Recepcionista, Veterinario, Administrador")]
        public async Task<IActionResult> GetById(int id)
        {
            var producto = await _service.GetById(id);

            if (producto == null)
                return NotFound("El producto no existe.");

            return Ok(producto);
        }

        // Análisis inteligente de inventario: demanda, cobertura y reposición.
        [HttpGet("inventario")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> GetInventario()
        {
            var inventario = await _service.GetInventario();

            return Ok(inventario);
        }

        // ==================================================
        // CATÁLOGO PÚBLICO
        // ==================================================

        // Obtener todos los productos del catálogo público.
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

                // NUEVO: enviar la cantidad real disponible.
                Stock = p.Stock,

                // Determinar si el producto está disponible.
                Disponible = p.Stock > 0,

                ImageUrl = p.ImageUrl

            }).ToList();

            return Ok(catalogo);
        }

        // Obtener un producto individual del catálogo público.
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

                // NUEVO: enviar el stock real del producto.
                Stock = producto.Stock,

                // Verificar disponibilidad.
                Disponible = producto.Stock > 0,

                ImageUrl = producto.ImageUrl
            };

            return Ok(catalogo);
        }

        // ==================================================
        // CREAR PRODUCTO
        // ==================================================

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

        // ==================================================
        // ACTUALIZAR PRODUCTO
        // ==================================================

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

        // ==================================================
        // ELIMINAR PRODUCTO
        // ==================================================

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

        // ==================================================
        // SUBIR IMAGEN DEL PRODUCTO
        // ==================================================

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

            // Validar que se haya seleccionado una imagen.
            if (file == null || file.Length == 0)
                return BadRequest("Debe seleccionar una imagen.");

            // Validar tamaño máximo de 5 MB.
            if (file.Length > 5 * 1024 * 1024)
                return BadRequest("La imagen no puede superar los 5 MB.");

            // Formatos de imagen permitidos.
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
                // Abrir el archivo seleccionado.
                using var stream = file.OpenReadStream();

                // Subir la imagen a UploadThing.
                var resultado = await _uploadthingService.UploadAsync(
                    stream,
                    Path.GetFileName(file.FileName),
                    file.ContentType,
                    file.Length
                );

                // Guardar la información de la imagen en la BD.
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