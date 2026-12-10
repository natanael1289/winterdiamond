namespace VeterinariaWeb.Models.Chat;

public class ChatMensajeDTO
{
    // "user" o "assistant"
    public string Rol { get; set; } = string.Empty;
    public string Contenido { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
}
