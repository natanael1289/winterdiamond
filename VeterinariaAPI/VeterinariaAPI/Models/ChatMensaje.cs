using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

// Mensajes del chatbot con IA. Cada conversación se identifica con un Guid.
[Table("chatmensaje")]
[Index("ConversacionId", Name = "IX_ChatMensaje_Conversacion")]
public partial class ChatMensaje
{
    [Key]
    public int IdChatMensaje { get; set; }

    public Guid ConversacionId { get; set; }

    // "user" o "assistant"
    [StringLength(20)]
    public string Rol { get; set; } = null!;

    [Column(TypeName = "text")]
    public string Contenido { get; set; } = null!;

    public DateTime Fecha { get; set; }
}
