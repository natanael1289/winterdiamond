using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Components.Authorization;
using VeterinariaWeb.Models.Veterinario;

namespace VeterinariaWeb.Services
{
    public class VeterinarioService
    {
        private readonly HttpClient _http;
        private readonly AuthenticationStateProvider _authStateProvider;

        public VeterinarioService(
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

        public async Task<List<VeterinarioResponseDTO>> GetAll()
        {
            using var solicitud = await CrearSolicitud(
                HttpMethod.Get,
                "api/Veterinario");

            using var respuesta = await _http.SendAsync(solicitud);

            await VerificarRespuesta(respuesta);

            return await respuesta.Content
                .ReadFromJsonAsync<List<VeterinarioResponseDTO>>()
                ?? new List<VeterinarioResponseDTO>();
        }

        public async Task<VeterinarioResponseDTO> Create(
            VeterinarioCreateDTO dto)
        {
            using var solicitud = await CrearSolicitud(
                HttpMethod.Post, "api/Veterinario");

            solicitud.Content = JsonContent.Create(dto);

            using var respuesta = await _http.SendAsync(solicitud);

            await VerificarRespuesta(respuesta);

            return await respuesta.Content
                .ReadFromJsonAsync<VeterinarioResponseDTO>()
                ?? throw new Exception(
                    "La API no devolvió el veterinario creado.");
        }

        public async Task<VeterinarioResponseDTO?> GetById(int id)
        {
            using var solicitud = await CrearSolicitud(
                HttpMethod.Get,
                $"api/Veterinario/{id}");

            using var respuesta = await _http.SendAsync(solicitud);

            if (respuesta.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;

            await VerificarRespuesta(respuesta);

            return await respuesta.Content
                .ReadFromJsonAsync<VeterinarioResponseDTO>();
        }

        private static async Task VerificarRespuesta(
            HttpResponseMessage respuesta)
        {
            if (!respuesta.IsSuccessStatusCode)
            {
                var detalle =
                    await respuesta.Content.ReadAsStringAsync();

                throw new HttpRequestException(
                    $"Error de la API ({(int)respuesta.StatusCode}): {detalle}",
                    null,
                    respuesta.StatusCode);
            }
        }
    }
}