using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Components.Authorization;
using VeterinariaWeb.Models.Empleado;

namespace VeterinariaWeb.Services;

public class EmpleadoService
{
    private readonly HttpClient _http;
    private readonly AuthenticationStateProvider _authStateProvider;

    public EmpleadoService(
        HttpClient http,
        AuthenticationStateProvider authStateProvider)
    {
        _http = http;
        _authStateProvider = authStateProvider;
    }

    private async Task<HttpRequestMessage> CrearSolicitud(
        HttpMethod metodo,
        string url)
    {
        var authState =
            await _authStateProvider.GetAuthenticationStateAsync();

        var token = authState.User.FindFirst("access_token")?.Value;

        if (string.IsNullOrWhiteSpace(token))
        {
            throw new UnauthorizedAccessException(
                "No se encontró el token de autenticación.");
        }

        var solicitud = new HttpRequestMessage(metodo, url);

        solicitud.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        return solicitud;
    }

    public async Task<List<EmpleadoResponseDTO>> GetAll()
    {
        using var solicitud = await CrearSolicitud(
            HttpMethod.Get, "api/Empleado");

        using var respuesta = await _http.SendAsync(solicitud);

        await VerificarRespuesta(respuesta);

        return await respuesta.Content
            .ReadFromJsonAsync<List<EmpleadoResponseDTO>>()
            ?? new List<EmpleadoResponseDTO>();
    }

    public async Task<EmpleadoResponseDTO?> GetById(int id)
    {
        using var solicitud = await CrearSolicitud(
            HttpMethod.Get, $"api/Empleado/{id}");

        using var respuesta = await _http.SendAsync(solicitud);

        if (respuesta.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        await VerificarRespuesta(respuesta);

        return await respuesta.Content
            .ReadFromJsonAsync<EmpleadoResponseDTO>();
    }

    public async Task<EmpleadoResponseDTO> Create(
        EmpleadoCreateDTO dto)
    {
        using var solicitud = await CrearSolicitud(
            HttpMethod.Post, "api/Empleado");

        solicitud.Content = JsonContent.Create(dto);

        using var respuesta = await _http.SendAsync(solicitud);

        await VerificarRespuesta(respuesta);

        return await respuesta.Content
            .ReadFromJsonAsync<EmpleadoResponseDTO>()
            ?? throw new Exception(
                "La API no devolvió el empleado creado.");
    }

    public async Task<EmpleadoResponseDTO> CreateConPerfil(
    EmpleadoConPerfilCreateDTO dto)
    {
        using var solicitud = await CrearSolicitud(
            HttpMethod.Post,
            "api/Empleado/con-perfil"
        );

        solicitud.Content = JsonContent.Create(dto);

        using var respuesta = await _http.SendAsync(solicitud);

        if (!respuesta.IsSuccessStatusCode)
        {
            var error = await respuesta.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                $"Error al crear el empleado: {error}"
            );
        }

        var empleado = await respuesta.Content
            .ReadFromJsonAsync<EmpleadoResponseDTO>();

        return empleado
            ?? throw new Exception("La API no devolvió el empleado creado.");
    }

    public async Task<EmpleadoResponseDTO?> Update(
        int id,
        EmpleadoUpdateDTO dto)
    {
        using var solicitud = await CrearSolicitud(
            HttpMethod.Put, $"api/Empleado/{id}");

        solicitud.Content = JsonContent.Create(dto);

        using var respuesta = await _http.SendAsync(solicitud);

        if (respuesta.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        await VerificarRespuesta(respuesta);

        return await respuesta.Content
            .ReadFromJsonAsync<EmpleadoResponseDTO>();
    }

    public async Task<EmpleadoResponseDTO?> UpdateConPerfil(
    int id,
    EmpleadoConPerfilUpdateDTO dto)
    {
        using var solicitud = await CrearSolicitud(
            HttpMethod.Put,
            $"api/Empleado/{id}");

        solicitud.Content = JsonContent.Create(dto);

        using var respuesta = await _http.SendAsync(solicitud);

        if (respuesta.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        await VerificarRespuesta(respuesta);

        return await respuesta.Content
            .ReadFromJsonAsync<EmpleadoResponseDTO>();
    }

    public async Task<bool> Delete(int id)
    {
        using var solicitud = await CrearSolicitud(
            HttpMethod.Delete, $"api/Empleado/{id}");

        using var respuesta = await _http.SendAsync(solicitud);

        if (respuesta.StatusCode == System.Net.HttpStatusCode.NotFound)
            return false;

        await VerificarRespuesta(respuesta);

        return true;
    }

    private static async Task VerificarRespuesta(
        HttpResponseMessage respuesta)
    {
        if (!respuesta.IsSuccessStatusCode)
        {
            var detalle = await respuesta.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                $"Error de la API ({(int)respuesta.StatusCode}): {detalle}",
                null,
                respuesta.StatusCode);
        }
    }
}