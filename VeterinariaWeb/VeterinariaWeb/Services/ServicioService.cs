using System.Net.Http.Json;
using VeterinariaWeb.Models.Servicio;

namespace VeterinariaWeb.Services;

public class ServicioService
{
    private readonly AuthenticatedApiClient _api;

    public ServicioService(AuthenticatedApiClient api)
    {
        _api = api;
    }

    public async Task<List<ServicioResponseDTO>> GetAll()
    {
        return await _api.GetFromJsonAsync<List<ServicioResponseDTO>>(
            "api/Servicio") ?? new List<ServicioResponseDTO>();
    }

    public async Task<ServicioResponseDTO?> GetById(int id)
    {
        return await _api.GetFromJsonAsync<ServicioResponseDTO>(
            $"api/Servicio/{id}");
    }

    public async Task<ServicioResponseDTO?> Create(ServicioCreateDTO dto)
    {
        var response = await _api.PostAsJsonAsync("api/Servicio", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<ServicioResponseDTO>();
    }

    public async Task<ServicioResponseDTO?> Update(
        int id, ServicioUpdateDTO dto)
    {
        var response = await _api.PutAsJsonAsync($"api/Servicio/{id}", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<ServicioResponseDTO>();
    }

    public async Task Delete(int id)
    {
        var response = await _api.DeleteAsync($"api/Servicio/{id}");

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
    }
}