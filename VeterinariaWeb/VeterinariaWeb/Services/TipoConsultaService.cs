
using System.Net;
using System.Net.Http.Json;
using VeterinariaWeb.Models.TipoConsulta;

namespace VeterinariaWeb.Services;

public class TipoConsultaService
{
    private readonly AuthenticatedApiClient _api;

    public TipoConsultaService(AuthenticatedApiClient api)
    {
        _api = api;
    }

    public async Task<List<TipoConsultaResponseDTO>> GetAll()
    {
        using var response = await _api.GetAsync("api/TipoConsulta");

        await VerificarRespuesta(response);

        return await response.Content
            .ReadFromJsonAsync<List<TipoConsultaResponseDTO>>()
            ?? new List<TipoConsultaResponseDTO>();
    }

    public async Task<TipoConsultaResponseDTO?> GetById(int id)
    {
        using var response = await _api.GetAsync(
            $"api/TipoConsulta/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        await VerificarRespuesta(response);

        return await response.Content
            .ReadFromJsonAsync<TipoConsultaResponseDTO>();
    }

    public async Task<TipoConsultaResponseDTO> Crear(
        TipoConsultaCreateDTO dto)
    {
        using var response = await _api.PostAsJsonAsync(
            "api/TipoConsulta", dto);

        await VerificarRespuesta(response);

        return await response.Content
            .ReadFromJsonAsync<TipoConsultaResponseDTO>()
            ?? throw new InvalidOperationException(
                "La API no devolvió los datos del tipo de consulta creado.");
    }

    public async Task<TipoConsultaResponseDTO?> Actualizar(
        int id, TipoConsultaUpdateDTO dto)
    {
        using var response = await _api.PutAsJsonAsync(
            $"api/TipoConsulta/{id}", dto);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        await VerificarRespuesta(response);

        return await response.Content
            .ReadFromJsonAsync<TipoConsultaResponseDTO>();
    }

    public async Task Eliminar(int id)
    {
        using var response = await _api.DeleteAsync(
            $"api/TipoConsulta/{id}");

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
