using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using VeterinariaAPI.DTOs.Chat;
using VeterinariaAPI.Services;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Controllers;

[ApiController]
[Route("api/chat")]
[AllowAnonymous] // El asistente está disponible también para visitantes sin sesión
[EnableRateLimiting("chat")]
public class ChatController : ControllerBase
{
    private readonly IChatService _service;
    private readonly ILogger<ChatController> _logger;

    public ChatController(IChatService service, ILogger<ChatController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // Al cliente nunca se le devuelven detalles de excepciones: solo mensajes genéricos.
    [HttpPost("enviar")]
    public async Task<IActionResult> Enviar([FromBody] ChatEnviarDTO request)
    {
        try
        {
            return Ok(await _service.EnviarAsync(request));
        }
        catch (ArgumentException ex)
        {
            // Mensajes de validación escritos por nosotros (vacío, demasiado largo)
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (ChatLimiteException ex)
        {
            return StatusCode(StatusCodes.Status429TooManyRequests, new
            {
                mensaje = ex.Message,
                limite = ex.Tipo == ChatLimite.Diario ? "diario" : "conversacion"
            });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "El chatbot no está configurado correctamente.");
            return StatusCode(503, new { mensaje = "El asistente no está disponible en este momento." });
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            _logger.LogWarning("Error al consultar la IA: {Tipo}", ex.GetType().Name);
            return StatusCode(502, new { mensaje = "Error de IA. Intentá de nuevo en unos minutos." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inesperado en el chatbot.");
            return StatusCode(500, new { mensaje = "Ocurrió un error inesperado." });
        }
    }

    [HttpGet("historial/{id:guid}")]
    public async Task<IActionResult> Historial(Guid id)
    {
        try
        {
            return Ok(await _service.ObtenerHistorialAsync(id));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener el historial del chatbot.");
            return StatusCode(500, new { mensaje = "No se pudo obtener el historial." });
        }
    }
}
