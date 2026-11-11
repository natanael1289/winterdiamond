
using System.Net;
using System.Net.Http.Json;
using VeterinariaWeb.Models.Veterinario;

namespace VeterinariaWeb.Services;

public class VeterinarioService
{
    private readonly AuthenticatedApiClient _api;

    public VeterinarioService(AuthenticatedApiClient api)
    {
        _api = api;
    }

    public async Task<List<VeterinarioResponseDTO>> GetAll()
    {
        using var response = await _api.GetAsync("api/Veterinario");

        await VerificarRespuesta(response);

        return await response.Content
            .ReadFromJsonAsync<List<VeterinarioResponseDTO>>()
            ?? new List<VeterinarioResponseDTO>();
    }

    public async Task<VeterinarioResponseDTO?> GetById(int id)
    {
        using var response = await _api.GetAsync($"api/Veterinario/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        await VerificarRespuesta(response);

        return await response.Content
            .ReadFromJsonAsync<VeterinarioResponseDTO>();
    }

    public async Task<VeterinarioResponseDTO> Create(
        VeterinarioCreateDTO dto)
    {
        using var response = await _api.PostAsJsonAsync(
            "api/Veterinario", dto);

        await VerificarRespuesta(response);

        return await response.Content
            .ReadFromJsonAsync<VeterinarioResponseDTO>()
            ?? throw new InvalidOperationException(
                "La API no devolvió el veterinario creado.");
    }

    private static async Task VerificarRespuesta(
        HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            var detalle = await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                $"Error HTTP {(int)response.StatusCode} " +
                $"({response.StatusCode}). Detalle: {detalle}",
                null,
                response.StatusCode);
        }
    }
}
