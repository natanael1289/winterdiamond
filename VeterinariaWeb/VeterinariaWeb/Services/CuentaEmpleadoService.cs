
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Components.Authorization;
using VeterinariaWeb.Models.Usuario;

namespace VeterinariaWeb.Services;

public class CuentaEmpleadoService
{
    private readonly HttpClient _http;
    private readonly AuthenticationStateProvider _authStateProvider;

    public CuentaEmpleadoService(
        HttpClient http,
        AuthenticationStateProvider authStateProvider)
    {
        _http = http;
        _authStateProvider = authStateProvider;
    }

    private async Task<HttpRequestMessage> CrearSolicitud(HttpMethod metodo, string url)
    {
        var estado = await _authStateProvider.GetAuthenticationStateAsync();
        var token = estado.User.FindFirst("access_token")?.Value;

        if (string.IsNullOrWhiteSpace(token))
            throw new UnauthorizedAccessException(
                "No se encontró el token de autenticación.");

        var solicitud = new HttpRequestMessage(metodo, url);
        solicitud.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        return solicitud;
    }

    public async Task<List<UsuarioResponseDTO>> GetAll()
    {
        using var solicitud = await CrearSolicitud(
            HttpMethod.Get, "api/Usuario");

        using var respuesta = await _http.SendAsync(solicitud);

        if (!respuesta.IsSuccessStatusCode)
        {
            var detalle = await respuesta.Content.ReadAsStringAsync();
            throw new HttpRequestException(
                $"Error al obtener usuarios: {detalle}",
                null,
                respuesta.StatusCode);
        }

        return await respuesta.Content.ReadFromJsonAsync<List<UsuarioResponseDTO>>()
               ?? new List<UsuarioResponseDTO>();
    }

    public async Task CrearCuenta(CrearCuentaEmpleadoDTO dto)
    {
        using var solicitud = await CrearSolicitud(
            HttpMethod.Post, "api/Usuario");

        solicitud.Content = JsonContent.Create(dto);

        using var respuesta = await _http.SendAsync(solicitud);

        if (!respuesta.IsSuccessStatusCode)
        {
            var detalle = await respuesta.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                $"Error al crear la cuenta ({(int)respuesta.StatusCode}): {detalle}",
                null,
                respuesta.StatusCode);
        }
    }
}
