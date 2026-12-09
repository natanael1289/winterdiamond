using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Headers;
using System.Text.Json;

namespace VeterinariaWeb.Services;

public sealed class AuthenticatedApiClient
{
    private readonly HttpClient _http;
    private readonly AuthenticationStateProvider _authenticationStateProvider;

    public AuthenticatedApiClient(
        HttpClient http,
        AuthenticationStateProvider authenticationStateProvider)
    {
        _http = http;
        _authenticationStateProvider = authenticationStateProvider;
    }

    public async Task<T?> GetFromJsonAsync<T>(string requestUri)
    {
        using var response = await SendAsync(HttpMethod.Get, requestUri);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<T>();
    }
    public Task<HttpResponseMessage> GetAsync(string requestUri)
    {
        return SendAsync(HttpMethod.Get, requestUri);
    }

    public Task<HttpResponseMessage> PostAsJsonAsync<T>(
        string requestUri,
        T value)
    {
        return SendAsync(HttpMethod.Post, requestUri, value);
    }

    public Task<HttpResponseMessage> PostAsync(
    string requestUri,
    HttpContent content)
    {
        return SendAsync(HttpMethod.Post, requestUri, content);
    }

    public Task<HttpResponseMessage> PutAsJsonAsync<T>(
        string requestUri,
        T value)
    {
        return SendAsync(HttpMethod.Put, requestUri, value);
    }

    public Task<HttpResponseMessage> PutAsync(string requestUri)
    {
        return SendAsync(HttpMethod.Put, requestUri);
    }

    public async Task<HttpResponseMessage> DeleteAsync(string requestUri)
    {
        var response = await SendAsync(HttpMethod.Delete, requestUri);
        await EnsureSuccessAsync(response);
        return response;
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
            return;

        var statusCode = response.StatusCode;
        var mensaje = await LeerMensajeErrorAsync(response);
        response.Dispose();

        if (string.IsNullOrWhiteSpace(mensaje))
        {
            mensaje = statusCode switch
            {
                System.Net.HttpStatusCode.Unauthorized =>
                    "Tu sesión no es válida o venció. Iniciá sesión nuevamente.",
                System.Net.HttpStatusCode.Forbidden =>
                    "No tenés permisos para realizar esta operación.",
                System.Net.HttpStatusCode.NotFound =>
                    "El registro que querés eliminar ya no existe.",
                _ => "No se pudo completar la operación."
            };
        }

        throw new HttpRequestException(mensaje, null, statusCode);
    }

    private static async Task<string?> LeerMensajeErrorAsync(
        HttpResponseMessage response)
    {
        var contenido = await response.Content.ReadAsStringAsync();

        if (string.IsNullOrWhiteSpace(contenido))
            return null;

        try
        {
            using var documento = JsonDocument.Parse(contenido);
            var raiz = documento.RootElement;

            if (raiz.ValueKind == JsonValueKind.Object)
            {
                foreach (var propiedad in raiz.EnumerateObject())
                {
                    if (!propiedad.Name.Equals("mensaje", StringComparison.OrdinalIgnoreCase) &&
                        !propiedad.Name.Equals("detail", StringComparison.OrdinalIgnoreCase) &&
                        !propiedad.Name.Equals("title", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    if (propiedad.Value.ValueKind != JsonValueKind.String)
                        continue;

                    var texto = propiedad.Value.GetString();

                    if (!string.IsNullOrWhiteSpace(texto))
                        return texto;
                }
            }

            if (raiz.ValueKind == JsonValueKind.String)
                return raiz.GetString();
        }
        catch (JsonException)
        {
            // El cuerpo no es JSON; se usa el texto tal cual.
        }

        return contenido.Trim().Trim('"');
    }

    private async Task<HttpResponseMessage> SendAsync<T>(
        HttpMethod method,
        string requestUri,
        T? value = default)
    {
        var authenticationState =
            await _authenticationStateProvider.GetAuthenticationStateAsync();

        using var request = new HttpRequestMessage(method, requestUri);
        var token = authenticationState.User.FindFirst("access_token")?.Value;

        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        if (value is not null)
        {
            request.Content = JsonContent.Create(value);
        }

        return await _http.SendAsync(request);
    }

    private async Task<HttpResponseMessage> SendAsync(
    HttpMethod method,
    string requestUri,
    HttpContent content)
    {
        var authenticationState =
            await _authenticationStateProvider.GetAuthenticationStateAsync();

        using var request = new HttpRequestMessage(method, requestUri);

        var token = authenticationState.User.FindFirst("access_token")?.Value;

        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        request.Content = content;

        return await _http.SendAsync(request);
    }

    private Task<HttpResponseMessage> SendAsync(
        HttpMethod method,
        string requestUri)
    {
        return SendAsync<object?>(method, requestUri);
    }
}
