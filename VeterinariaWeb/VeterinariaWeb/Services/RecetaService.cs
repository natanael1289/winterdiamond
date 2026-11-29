
using System.Net;
using System.Net.Http.Json;
using VeterinariaWeb.Models.Receta;

namespace VeterinariaWeb.Services;

public class RecetaService
{
    private readonly AuthenticatedApiClient _api;

    public RecetaService(AuthenticatedApiClient api)
    {
        _api = api;
    }

    public async Task<List<RecetaResponseDTO>> GetAll()
    {
        using var response = await _api.GetAsync("api/Receta");
        await VerificarRespuesta(response);

        return await response.Content.ReadFromJsonAsync<List<RecetaResponseDTO>>()
               ?? new List<RecetaResponseDTO>();
    }

    public async Task<RecetaResponseDTO?> GetById(int id)
    {
        using var response = await _api.GetAsync($"api/Receta/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        await VerificarRespuesta(response);

        return await response.Content.ReadFromJsonAsync<RecetaResponseDTO>();
    }

    public async Task<RecetaResponseDTO> Crear(RecetaCreateDTO dto)
    {
        using var response = await _api.PostAsJsonAsync("api/Receta", dto);
        await VerificarRespuesta(response);

        return await response.Content.ReadFromJsonAsync<RecetaResponseDTO>()
               ?? throw new InvalidOperationException(
                   "La API no devolvió los datos de la receta creada.");
    }

    public async Task<RecetaResponseDTO?> Actualizar(int id, RecetaUpdateDTO dto)
    {
        using var response = await _api.PutAsJsonAsync($"api/Receta/{id}", dto);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        await VerificarRespuesta(response);

        return await response.Content.ReadFromJsonAsync<RecetaResponseDTO>();
    }

    public async Task Eliminar(int id)
    {
        using var response = await _api.DeleteAsync($"api/Receta/{id}");
        await VerificarRespuesta(response);
    }

    private static async Task VerificarRespuesta(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            var detalle = await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                $"Error HTTP {(int)response.StatusCode} ({response.StatusCode}). Detalle: {detalle}",
                null,
                response.StatusCode);
        }
    }
}
