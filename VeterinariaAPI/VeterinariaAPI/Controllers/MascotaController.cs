using Microsoft.AspNetCore.Authorization; // <-- Necesario para [Authorize]
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using VeterinariaAPI.DTOs.Mascota;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Exige que cualquier petición tenga un token JWT válido por defecto
    public class MascotaController : ControllerBase
    {
        private readonly MascotaService _service;
        private readonly ClienteService _clienteService;

        public MascotaController(MascotaService service, ClienteService clienteService)
        {
            _service = service;
            _clienteService = clienteService;
        }

        // Ver todas las mascotas del sistema: Exclusivo para el personal de la clínica
        [HttpGet]
        [Authorize(Roles = "Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> GetAll()
        {
            var mascotas = await _service.GetAll();

            return Ok(mascotas);
        }

        // Ver una mascota por ID: Accesible para Clientes (sus mascotas) y el Personal
        [HttpGet("{id}")]
        [Authorize(Roles = "Cliente, Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> GetById(int id)
        {
            var mascota = await _service.GetById(id);

            if (mascota == null)
                return NotFound("No se encontró la mascota.");

            return Ok(mascota);
        }

        // Registrar una mascota: Permitido para Clientes y Personal autorizado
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

            return CreatedAtAction(
                nameof(GetById),
                new { id = nuevaMascota.IdMascota },
                nuevaMascota
            );
        }

        // Actualizar una mascota: Permitido para Clientes y Personal
        [HttpPut("{id}")]
        [Authorize(Roles = "Cliente, Veterinario, Recepcionista, Administrador")]
        public async Task<IActionResult> Update(int id, [FromBody] MascotaUpdateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            var mascota = await _service.Update(id, dto);

            if (mascota == null)
                return NotFound("No se encontró la mascota a actualizar.");

            return Ok(mascota);
        }
       

// GET: api/Mascota/mis-mascotas
// Obtener únicamente las mascotas del cliente autenticado.
[HttpGet("mis-mascotas")]
[Authorize(Roles = "Cliente")]
public async Task<IActionResult> GetMyPets()
        {
            // Obtener el ID del usuario desde el token JWT.
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(claim, out var userId))
            {
                return Unauthorized();
            }

            // Buscar el perfil de cliente asociado al usuario.
            var cliente = await _clienteService.GetForUser(userId);

            if (cliente == null)
            {
                return NotFound(new
                {
                    mensaje = "No hay un perfil de cliente asociado a este usuario."
                });
            }

            // Obtener solamente las mascotas de ese cliente.
            var mascotas = await _service.GetByCliente(cliente.IdCliente);

            return Ok(mascotas);
        }


        // Eliminar una mascota: Reservado para Recepcionistas y Administradores por control de registros
        [HttpDelete("{id}")]
        [Authorize(Roles = "Recepcionista, Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminado = await _service.Delete(id);

            if (!eliminado)
                return NotFound("No se encontró la mascota a eliminar.");

            return NoContent();
        }
    }
}