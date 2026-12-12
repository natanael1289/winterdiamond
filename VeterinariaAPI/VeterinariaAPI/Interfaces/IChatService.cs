using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Chat;
using VeterinariaAPI.Models;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Interfaces;

public interface IChatService
{
    Task<ChatRespuestaDTO> EnviarAsync(ChatEnviarDTO dto);
    Task<List<ChatMensajeDTO>> ObtenerHistorialAsync(Guid id);
}
