using Microsoft.Extensions.Caching.Memory;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Services;

public enum ChatLimite
{
    Permitido,
    PorConversacion,
    Diario
}

// Excepción que el controlador traduce a 429
public class ChatLimiteException : Exception
{
    public ChatLimite Tipo { get; }

    public ChatLimiteException(ChatLimite tipo, string mensaje) : base(mensaje)
    {
        Tipo = tipo;
    }
}

// Límites propios del chatbot (además del límite global por minuto de Program.cs):
// - por conversación: N mensajes por minuto por ConversacionId
// - diario global: CHATBOT_LIMITE_DIARIO mensajes por día (por defecto 500)
// Se registra como Singleton: los contadores viven en memoria mientras la API está levantada.
public class ChatLimiteService : IChatLimiteService
{
    public const int MensajesPorMinutoPorConversacion = 8;
    private const int LimiteDiarioPorDefecto = 500;
    private static readonly TimeSpan Ventana = TimeSpan.FromMinutes(1);

    private readonly IMemoryCache _cache;
    private readonly int _limiteDiario;
    private readonly object _lock = new();

    private DateOnly _dia = DateOnly.FromDateTime(DateTime.Now);
    private int _usosHoy;

    public ChatLimiteService(IMemoryCache cache, IConfiguration config)
    {
        _cache = cache;
        _limiteDiario = int.TryParse(config["CHATBOT_LIMITE_DIARIO"], out var limite) && limite > 0
            ? limite
            : LimiteDiarioPorDefecto;
    }

    // Registra un uso si está permitido; si no, devuelve qué límite se superó.
    public ChatLimite Intentar(Guid conversacionId)
    {
        var ahora = DateTime.UtcNow;
        var clave = $"chat:limite:{conversacionId}";

        lock (_lock)
        {
            var hoy = DateOnly.FromDateTime(DateTime.Now);
            if (hoy != _dia)
            {
                _dia = hoy;
                _usosHoy = 0;
            }

            var usos = _cache.GetOrCreate(clave, entrada =>
            {
                entrada.SlidingExpiration = TimeSpan.FromMinutes(2);
                return new Queue<DateTime>();
            })!;

            while (usos.Count > 0 && ahora - usos.Peek() >= Ventana)
                usos.Dequeue();

            if (usos.Count >= MensajesPorMinutoPorConversacion)
                return ChatLimite.PorConversacion;

            if (_usosHoy >= _limiteDiario)
                return ChatLimite.Diario;

            usos.Enqueue(ahora);
            _usosHoy++;
            return ChatLimite.Permitido;
        }
    }
}
