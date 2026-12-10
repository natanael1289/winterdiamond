using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using VeterinariaWeb.Models.Chat;

namespace VeterinariaWeb.Services;

// Error del chatbot con un mensaje listo para mostrar al usuario
public class ChatbotException : Exception
{
    public ChatbotException(string mensaje) : base(mensaje) { }
}

// Habla con el endpoint api/chat de la API (no necesita sesión iniciada)
public class ChatbotService
{
    public const string MensajeTrabado = "Me trabé un momento. Probá enviar tu mensaje de nuevo en unos segundos.";
    public const string MensajeMuchos = "Recibí muchos mensajes seguidos. Esperá un minuto y seguimos.";
    public const string MensajeSinConexion = "No me puedo conectar ahora. Revisá tu conexión y probá de nuevo.";
    private const string MensajeInvalido = "No pude leer tu mensaje. Revisá que no esté vacío ni supere los 1000 caracteres.";

    private readonly HttpClient _http;

    public ChatbotService(IHttpClientFactory factory)
    {
        _http = factory.CreateClient("VeterinariaAPI");
    }

    public async Task<ChatRespuestaDTO> Enviar(Guid? conversacionId, string mensaje)
    {
        var dto = new ChatEnviarDTO
        {
            ConversacionId = conversacionId,
            Mensaje = mensaje
        };

        HttpResponseMessage response;

        try
        {
            response = await _http.PostAsJsonAsync("api/chat/enviar", dto);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            throw new ChatbotException(MensajeSinConexion);
        }

        using (response)
        {
            if (response.IsSuccessStatusCode)
            {
                try
                {
                    var respuesta = await response.Content.ReadFromJsonAsync<ChatRespuestaDTO>();
                    if (respuesta is not null && !string.IsNullOrWhiteSpace(respuesta.Respuesta))
                        return respuesta;
                }
                catch (JsonException) { }

                throw new ChatbotException(MensajeTrabado);
            }

            switch (response.StatusCode)
            {
                case HttpStatusCode.TooManyRequests:
                    // El tope diario trae su propio mensaje; el resto es "esperá un minuto"
                    var (mensaje429, limite) = await LeerErrorAsync(response);
                    throw new ChatbotException(limite == "diario" && mensaje429 is not null ? mensaje429 : MensajeMuchos);

                case HttpStatusCode.BadRequest:
                    var (mensaje400, _) = await LeerErrorAsync(response);
                    throw new ChatbotException(mensaje400 ?? MensajeInvalido);

                default:
                    // 502, 503 y cualquier otro error
                    throw new ChatbotException(MensajeTrabado);
            }
        }
    }

    public async Task<List<ChatMensajeDTO>> Historial(Guid conversacionId)
    {
        try
        {
            return await _http.GetFromJsonAsync<List<ChatMensajeDTO>>(
                $"api/chat/historial/{conversacionId}") ?? new List<ChatMensajeDTO>();
        }
        catch
        {
            return new List<ChatMensajeDTO>();
        }
    }

    // Lee { "mensaje": "...", "limite": "..." } del cuerpo de error, si existe
    private static async Task<(string? Mensaje, string? Limite)> LeerErrorAsync(HttpResponseMessage response)
    {
        try
        {
            var texto = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(texto))
                return (null, null);

            using var json = JsonDocument.Parse(texto);
            if (json.RootElement.ValueKind != JsonValueKind.Object)
                return (null, null);

            string? Leer(string nombre) =>
                json.RootElement.TryGetProperty(nombre, out var p) && p.ValueKind == JsonValueKind.String
                    ? p.GetString()
                    : null;

            var mensaje = Leer("mensaje");
            return (string.IsNullOrWhiteSpace(mensaje) ? null : mensaje, Leer("limite"));
        }
        catch (Exception ex) when (ex is JsonException or HttpRequestException)
        {
            return (null, null);
        }
    }
}
