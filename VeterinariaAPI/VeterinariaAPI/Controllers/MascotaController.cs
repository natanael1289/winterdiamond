using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using VeterinariaAPI.DTOs.Mascota;
using VeterinariaAPI.Services;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MascotaController : ControllerBase
    {
        private readonly IMascotaService _service;
        private readonly IClienteService _clienteService;
        private readonly IUploadthingService _uploadService;

        public MascotaController(
            IMascotaService service,
            IClienteService clienteService,
            IUploadthingService uploadService)
        {
            _service = service;
            _clienteService = clienteService;
            _uploadService = uploadService;
        }

        [HttpGet]
        [Authorize(Roles = "Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> GetAll()
        {
            var mascotas = await _service.GetAll();
            return Ok(mascotas);
        }

        [HttpGet("buscar")]
        [Authorize(Roles = "Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> Buscar(
            [FromQuery] string? nombre = null,
            [FromQuery] string? especie = null,
            [FromQuery] string? raza = null,
            [FromQuery] int? idCliente = null,
            [FromQuery] int pagina = 1,
            [FromQuery] int tamano = 5)
        {
            try
            {
                var resultado = await _service.BuscarAsync(
                    nombre,
                    especie,
                    raza,
                    idCliente,
                    pagina,
                    tamano);

                return Ok(resultado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Cliente, Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> GetById(int id)
        {
            var mascota = await _service.GetById(id);

            if (mascota == null)
                return NotFound("No se encontró la mascota.");

            if (User.IsInRole("Cliente"))
            {
                var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (!int.TryParse(claim, out var userId))
                    return Unauthorized();

                var cliente = await _clienteService.GetForUser(userId);

                if (cliente == null || mascota.IdCliente != cliente.IdCliente)
                    return NotFound("No se encontró la mascota.");
            }

            return Ok(mascota);
        }

        [HttpPost]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Create([FromBody] MascotaCreateDTO dto)
        {
            var nuevaMascota = await _service.Create(dto);

            if (nuevaMascota == null)
                return BadRequest("No se pudo registrar la mascota.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = nuevaMascota.IdMascota },
                nuevaMascota
            );
        }

        [HttpPost("mi-mascota")]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> CreateMyPet(
            [FromBody] MascotaClienteCreateDTO dto)
        {
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(claim, out var userId))
                return Unauthorized();

            var cliente = await _clienteService.GetForUser(userId);

            if (cliente == null)
            {
                return NotFound(new
                {
                    mensaje = "No hay un perfil de cliente asociado a este usuario."
                });
            }

            var mascotaDTO = new MascotaCreateDTO
            {
                Nombre = dto.Nombre,
                Especie = dto.Especie,
                Raza = dto.Raza,
                Sexo = dto.Sexo,
                FechaNacimiento = dto.FechaNacimiento,
                Peso = dto.Peso,
                Observaciones = dto.Observaciones,

                IdCliente = cliente.IdCliente
            };

            var nuevaMascota = await _service.Create(mascotaDTO);

            if (nuevaMascota == null)
                return BadRequest("No se pudo registrar la mascota.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = nuevaMascota.IdMascota },
                nuevaMascota
            );
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> Update(int id, [FromBody] MascotaUpdateDTO dto)
        {
            var mascota = await _service.Update(id, dto);

            if (mascota == null)
                return NotFound("No se encontró la mascota a actualizar.");

            return Ok(mascota);
        }

        [HttpPut("mi-mascota/{id:int}")]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> UpdateMyPet(
            int id, [FromBody] MascotaClienteCreateDTO dto)
        {
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(claim, out var userId))
                return Unauthorized();

            var cliente = await _clienteService.GetForUser(userId);
            if (cliente == null)
                return NotFound("No se encontró la mascota.");

            var actualizado = await _service.UpdateMyPet(id, cliente.IdCliente, dto);
            if (!actualizado)
                return NotFound("No se encontró la mascota.");

            return NoContent();
        }

        [HttpPost("{id:int}/imagen")]
        [Consumes("multipart/form-data")]
        [Authorize(Roles = "Cliente, Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> UploadImage(
            int id,
            [FromForm] IFormFile file)
        {
            var mascota = await _service.GetById(id);

            if (mascota == null)
                return NotFound("No se encontró la mascota.");

            if (User.IsInRole("Cliente"))
            {
                var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (!int.TryParse(claim, out var userId))
                    return Unauthorized();

                var cliente = await _clienteService.GetForUser(userId);

                if (cliente == null || mascota.IdCliente != cliente.IdCliente)
                    return NotFound("No se encontró la mascota.");
            }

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

                var resultado = await _uploadService.UploadAsync(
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
                    return NotFound("No se encontró la mascota.");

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

        [HttpGet("mis-mascotas")]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> GetMyPets()
        {
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(claim, out var userId))
                return Unauthorized();

            var cliente = await _clienteService.GetForUser(userId);

            if (cliente == null)
            {
                return NotFound(new
                {
                    mensaje = "No hay un perfil de cliente asociado a este usuario."
                });
            }

            var mascotas = await _service.GetByCliente(cliente.IdCliente);

            return Ok(mascotas);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var eliminado = await _service.Delete(id);

                if (!eliminado)
                    return NotFound("No se encontró la mascota a eliminar.");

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
