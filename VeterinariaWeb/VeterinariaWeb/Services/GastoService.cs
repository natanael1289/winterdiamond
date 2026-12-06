using System.Net.Http.Json;
using VeterinariaWeb.Models.Gasto;

namespace VeterinariaWeb.Services;

public class GastoService
{
    private readonly AuthenticatedApiClient _api;

    public GastoService(AuthenticatedApiClient api)
    {
        _api = api;
    }

    public async Task<List<GastoResponseDTO>> GetAll()
    {
        return await _api.GetFromJsonAsync<List<GastoResponseDTO>>(
            "api/Gasto") ?? new List<GastoResponseDTO>();
    }

    public async Task<GastoResponseDTO?> GetById(int id)
    {
        return await _api.GetFromJsonAsync<GastoResponseDTO>(
            $"api/Gasto/{id}");
    }

    public async Task<GastoResponseDTO?> Create(GastoCreateDTO dto)
    {
        var response = await _api.PostAsJsonAsync("api/Gasto", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<GastoResponseDTO>();
    }

    public async Task<GastoResponseDTO?> Update(int id, GastoUpdateDTO dto)
    {
        var response = await _api.PutAsJsonAsync($"api/Gasto/{id}", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<GastoResponseDTO>();
    }

    public async Task Delete(int id)
    {
        var response = await _api.DeleteAsync($"api/Gasto/{id}");

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
    }
}
