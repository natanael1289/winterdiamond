using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Chat;

public class ChatEnviarDTO
{
    // Null en el primer mensaje: la API crea una conversación nueva.
    public Guid? ConversacionId { get; set; }

    [Required]
    [StringLength(1000)]
    public string Mensaje { get; set; } = null!;
}
