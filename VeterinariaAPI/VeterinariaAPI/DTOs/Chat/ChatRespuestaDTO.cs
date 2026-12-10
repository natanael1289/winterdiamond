namespace VeterinariaAPI.DTOs.Chat;

public class ChatRespuestaDTO
{
    public Guid ConversacionId { get; set; }
    public string Respuesta { get; set; } = string.Empty;
}
