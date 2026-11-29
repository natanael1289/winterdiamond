
using System.Net;
using System.Net.Http.Json;
using VeterinariaWeb.Models.DetalleReceta;

namespace VeterinariaWeb.Services;

public class DetalleRecetaService
{
    private readonly AuthenticatedApiClient _api;

    public DetalleRecetaService(AuthenticatedApiClient api)
    {
        _api = api;
    }

    public async Task<List<DetalleRecetaResponseDTO>> GetAll()
    {
        using var response = await _api.GetAsync("api/DetalleReceta");
        await VerificarRespuesta(response);

        return await response.Content.ReadFromJsonAsync<List<DetalleRecetaResponseDTO>>()
               ?? new List<DetalleRecetaResponseDTO>();
    }

    public async Task<DetalleRecetaResponseDTO?> GetById(int id)
    {
        using var response = await _api.GetAsync($"api/DetalleReceta/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        await VerificarRespuesta(response);

        return await response.Content.ReadFromJsonAsync<DetalleRecetaResponseDTO>();
    }

    public async Task<DetalleRecetaResponseDTO> Crear(DetalleRecetaCreateDTO dto)
    {
        using var response = await _api.PostAsJsonAsync("api/DetalleReceta", dto);
        await VerificarRespuesta(response);

        return await response.Content.ReadFromJsonAsync<DetalleRecetaResponseDTO>()
               ?? throw new InvalidOperationException(
                   "La API no devolvió los datos del detalle de receta creado.");
    }

    public async Task<DetalleRecetaResponseDTO?> Actualizar(
        int id, DetalleRecetaUpdateDTO dto)
    {
        using var response = await _api.PutAsJsonAsync($"api/DetalleReceta/{id}", dto);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        await VerificarRespuesta(response);

        return await response.Content.ReadFromJsonAsync<DetalleRecetaResponseDTO>();
    }

    public async Task Eliminar(int id)
    {
        using var response = await _api.DeleteAsync($"api/DetalleReceta/{id}");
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
