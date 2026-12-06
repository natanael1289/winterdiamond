using System.Net;
using System.Net.Http.Json;
using VeterinariaWeb.Models.Mascota;

namespace VeterinariaWeb.Services;

public class MascotaService
{
    private readonly AuthenticatedApiClient _api;

    public MascotaService(AuthenticatedApiClient api)
    {
        _api = api;
    }

    public async Task<List<MascotaResponseDTO>> GetAll()
    {
        using var response = await _api.GetAsync("api/Mascota");

        await VerificarRespuesta(response);

        return await response.Content.ReadFromJsonAsync<List<MascotaResponseDTO>>()
               ?? new List<MascotaResponseDTO>();
    }

    public async Task<List<MascotaResponseDTO>> GetMisMascotas()
    {
        using var response = await _api.GetAsync("api/Mascota/mis-mascotas");

        await VerificarRespuesta(response);

        return await response.Content.ReadFromJsonAsync<List<MascotaResponseDTO>>()
               ?? new List<MascotaResponseDTO>();
    }

    public async Task<MascotaResponseDTO?> GetById(int id)
    {
        using var response = await _api.GetAsync($"api/Mascota/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        await VerificarRespuesta(response);

        return await response.Content.ReadFromJsonAsync<MascotaResponseDTO>();
    }

    public async Task<MascotaResponseDTO> Crear(MascotaCreateDTO dto)
    {
        using var response = await _api.PostAsJsonAsync("api/Mascota", dto);

        await VerificarRespuesta(response);

        return await response.Content.ReadFromJsonAsync<MascotaResponseDTO>()
               ?? throw new InvalidOperationException(
                   "La API no devolvió los datos de la mascota creada.");
    }

    public async Task<MascotaResponseDTO?> Actualizar(int id, MascotaUpdateDTO dto)
    {
        using var response = await _api.PutAsJsonAsync($"api/Mascota/{id}", dto);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        await VerificarRespuesta(response);

        return await response.Content.ReadFromJsonAsync<MascotaResponseDTO>();
    }

    public async Task Eliminar(int id)
    {
        using var response = await _api.DeleteAsync($"api/Mascota/{id}");

        await VerificarRespuesta(response);
    }

    private static async Task VerificarRespuesta(HttpResponseMessage response)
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