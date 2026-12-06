
using System.Net;
using System.Net.Http.Json;
using VeterinariaWeb.Models.Consulta;

namespace VeterinariaWeb.Services;

public class ConsultaService
{
    private readonly AuthenticatedApiClient _api;

    public ConsultaService(AuthenticatedApiClient api)
    {
        _api = api;
    }

    public async Task<List<ConsultaResponseDTO>> GetAll()
    {
        using var response = await _api.GetAsync("api/Consulta");

        await VerificarRespuesta(response);

        return await response.Content
            .ReadFromJsonAsync<List<ConsultaResponseDTO>>()
            ?? new List<ConsultaResponseDTO>();
    }

    public async Task<List<ConsultaResponseDTO>> GetMisConsultas()
    {
        using var response = await _api.GetAsync("api/Consulta/mis-consultas");

        await VerificarRespuesta(response);

        return await response.Content
            .ReadFromJsonAsync<List<ConsultaResponseDTO>>()
            ?? new List<ConsultaResponseDTO>();
    }

    public async Task<ConsultaResponseDTO?> GetById(int id)
    {
        using var response = await _api.GetAsync($"api/Consulta/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        await VerificarRespuesta(response);

        return await response.Content
            .ReadFromJsonAsync<ConsultaResponseDTO>();
    }

    public async Task<ConsultaResponseDTO> Crear(
        ConsultaCreateDTO dto)
    {
        using var response = await _api.PostAsJsonAsync(
            "api/Consulta", dto);

        await VerificarRespuesta(response);

        return await response.Content
            .ReadFromJsonAsync<ConsultaResponseDTO>()
            ?? throw new InvalidOperationException(
                "La API no devolvió los datos de la consulta creada.");
    }

    public async Task<ConsultaResponseDTO?> Actualizar(
        int id, ConsultaUpdateDTO dto)
    {
        using var response = await _api.PutAsJsonAsync(
            $"api/Consulta/{id}", dto);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        await VerificarRespuesta(response);

        return await response.Content
            .ReadFromJsonAsync<ConsultaResponseDTO>();
    }

    public async Task Eliminar(int id)
    {
        using var response = await _api.DeleteAsync(
            $"api/Consulta/{id}");

        await VerificarRespuesta(response);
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
