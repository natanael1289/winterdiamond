using Microsoft.AspNetCore.Authorization; // <-- Necesario para [Authorize]
using Microsoft.AspNetCore.Mvc;
using VeterinariaAPI.DTOs.Resena;
using VeterinariaAPI.Services;

namespace VeterinariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Exige que cualquier petición tenga un token JWT válido por defecto
    public class ResenaController : ControllerBase
    {
        private readonly ResenaService _service;

        public ResenaController(ResenaService service)
        {
            _service = service;
        }

        // Ver todas las reseñas: Accesible para todo el personal y los clientes (para ver opiniones públicas)
        [HttpGet]
        [Authorize(Roles = "Cliente, Veterinario, Recepcionista, Administrador")]
        public ActionResult<List<ResenaResponseDTO>> GetAll()
        {
            return Ok(_service.GetAll());
        }

        // Ver una reseña por ID
        [HttpGet("{id}")]
        [Authorize(Roles = "Cliente, Veterinario, Recepcionista, Administrador")]
        public ActionResult<ResenaResponseDTO> GetById(int id)
        {
            var resena = _service.GetById(id);

            if (resena == null)
                return NotFound(new { mensaje = "Reseña no encontrada." });

            return Ok(resena);
        }

        // Crear una reseña: Principalmente tarea del Cliente, con soporte del personal si es necesario
        [HttpPost]
        [Authorize(Roles = "Cliente, Recepcionista, Administrador")]
        public ActionResult<ResenaResponseDTO> Create(
            [FromBody] ResenaCreateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            if (!_service.ReferenciasValidas(
                dto.IdCliente, dto.IdServicioMascota, dto.IdConsulta))
            {
                return BadRequest(new
                {
                    mensaje = "El cliente o la referencia no existen, o debe indicarse una sola consulta o servicio."
                });
            }

            var resena = _service.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = resena.IdResena },
                resena
            );
        }

        // Actualizar una reseña: Permitido para Clientes y Personal autorizado
        [HttpPut("{id}")]
        [Authorize(Roles = "Cliente, Recepcionista, Administrador")]
        public ActionResult<ResenaResponseDTO> Update(
            int id, [FromBody] ResenaUpdateDTO dto) // <-- Se añade [FromBody] explícitamente
        {
            if (_service.GetById(id) == null)
                return NotFound(new { mensaje = "Reseña no encontrada." });

            if (!_service.ReferenciasValidas(
                dto.IdCliente, dto.IdServicioMascota, dto.IdConsulta))
            {
                return BadRequest(new
                {
                    mensaje = "El cliente o la referencia no existen, o debe indicarse una sola consulta o servicio."
                });
            }

            var resena = _service.Update(id, dto);

            return Ok(resena);
        }

        // Eliminar una reseña: Permitido al cliente dueño o moderado por Recepcionistas y Administradores
        [HttpDelete("{id}")]
        [Authorize(Roles = "Cliente, Recepcionista, Administrador")]
        public IActionResult Delete(int id)
        {
            var resena = _service.GetById(id);

            if (resena == null)
                return NotFound(new { mensaje = "Reseña no encontrada." });

            _service.Delete(id);

            return NoContent();
        }
    }
}