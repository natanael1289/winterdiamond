using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.Models;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Repositories
{
    public class ChatRepository : IChatRepository
    {
        private readonly VeterinariaContext _context;

        public ChatRepository(VeterinariaContext context)
        {
            _context = context;
        }

        // Guarda juntos la pregunta del usuario y la respuesta de la IA
        public async Task AddPairAsync(ChatMensaje usuario, ChatMensaje asistente)
        {
            _context.ChatMensaje.AddRange(usuario, asistente);
            await _context.SaveChangesAsync();
        }

        public async Task<List<ChatMensaje>> GetByConversacionAsync(Guid conversacionId)
        {
            return await _context.ChatMensaje
                .AsNoTracking()
                .Where(m => m.ConversacionId == conversacionId)
                .OrderBy(m => m.Fecha)
                .ThenBy(m => m.IdChatMensaje)
                .ToListAsync();
        }

        // Últimos mensajes para darle contexto a la IA sin mandar toda la conversación
        public async Task<List<ChatMensaje>> GetUltimosAsync(Guid conversacionId, int cantidad)
        {
            var ultimos = await _context.ChatMensaje
                .AsNoTracking()
                .Where(m => m.ConversacionId == conversacionId)
                .OrderByDescending(m => m.Fecha)
                .ThenByDescending(m => m.IdChatMensaje)
                .Take(cantidad)
                .ToListAsync();

            ultimos.Reverse();
            return ultimos;
        }
    }
}
