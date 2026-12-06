
using System.Net.Http.Json;
using VeterinariaWeb.Models.ServicioMascota;

namespace VeterinariaWeb.Services;

public class ServicioMascotaService
{
    private readonly AuthenticatedApiClient _api;

    public ServicioMascotaService(AuthenticatedApiClient api)
    {
        _api = api;
    }

    public async Task<List<ServicioMascotaResponseDTO>> GetAll()
    {
        return await _api.GetFromJsonAsync<List<ServicioMascotaResponseDTO>>(
            "api/ServicioMascota") ?? new List<ServicioMascotaResponseDTO>();
    }

    public async Task<List<ServicioMascotaResponseDTO>> GetMisServicios()
    {
        return await _api.GetFromJsonAsync<List<ServicioMascotaResponseDTO>>(
            "api/ServicioMascota/mis-servicios") ?? new List<ServicioMascotaResponseDTO>();
    }

    public async Task<ServicioMascotaResponseDTO?> GetById(int id)
    {
        return await _api.GetFromJsonAsync<ServicioMascotaResponseDTO>(
            $"api/ServicioMascota/{id}");
    }

    public async Task<ServicioMascotaResponseDTO?> Create(ServicioMascotaCreateDTO dto)
    {
        var response = await _api.PostAsJsonAsync("api/ServicioMascota", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<ServicioMascotaResponseDTO>();
    }

    public async Task<ServicioMascotaResponseDTO?> Update(
        int id, ServicioMascotaUpdateDTO dto)
    {
        var response = await _api.PutAsJsonAsync(
            $"api/ServicioMascota/{id}", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<ServicioMascotaResponseDTO>();
    }

    public async Task Delete(int id)
    {
        var response = await _api.DeleteAsync($"api/ServicioMascota/{id}");

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
    }
}
