
using System.Net;
using System.Net.Http.Json;
using VeterinariaWeb.Models.Vacunacion;

namespace VeterinariaWeb.Services;

public class VacunacionService
{
    private readonly AuthenticatedApiClient _api;

    public VacunacionService(AuthenticatedApiClient api)
    {
        _api = api;
    }

    public async Task<List<VacunacionResponseDTO>> GetAll()
    {
        using var response = await _api.GetAsync("api/Vacunacion");

        await VerificarRespuesta(response);

        return await response.Content.ReadFromJsonAsync<List<VacunacionResponseDTO>>()
               ?? new List<VacunacionResponseDTO>();
    }

    public async Task<VacunacionResponseDTO?> GetById(int id)
    {
        using var response = await _api.GetAsync($"api/Vacunacion/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        await VerificarRespuesta(response);

        return await response.Content.ReadFromJsonAsync<VacunacionResponseDTO>();
    }

    public async Task<VacunacionResponseDTO> Crear(VacunacionCreateDTO dto)
    {
        using var response = await _api.PostAsJsonAsync("api/Vacunacion", dto);

        await VerificarRespuesta(response);

        return await response.Content.ReadFromJsonAsync<VacunacionResponseDTO>()
               ?? throw new InvalidOperationException(
                   "La API no devolvió los datos de la vacunación creada.");
    }

    public async Task<VacunacionResponseDTO?> Actualizar(
        int id, VacunacionUpdateDTO dto)
    {
        using var response = await _api.PutAsJsonAsync(
            $"api/Vacunacion/{id}", dto);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        await VerificarRespuesta(response);

        return await response.Content.ReadFromJsonAsync<VacunacionResponseDTO>();
    }

    public async Task Eliminar(int id)
    {
        using var response = await _api.DeleteAsync($"api/Vacunacion/{id}");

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
