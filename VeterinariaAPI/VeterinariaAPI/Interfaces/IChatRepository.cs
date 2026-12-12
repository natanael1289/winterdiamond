using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Interfaces;

public interface IChatRepository
{
    Task AddPairAsync(ChatMensaje usuario, ChatMensaje asistente);
    Task<List<ChatMensaje>> GetByConversacionAsync(Guid conversacionId);
    Task<List<ChatMensaje>> GetUltimosAsync(Guid conversacionId, int cantidad);
}
