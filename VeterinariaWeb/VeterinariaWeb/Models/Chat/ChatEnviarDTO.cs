namespace VeterinariaWeb.Models.Chat;

public class ChatEnviarDTO
{
    public Guid? ConversacionId { get; set; }
    public string Mensaje { get; set; } = string.Empty;
}
