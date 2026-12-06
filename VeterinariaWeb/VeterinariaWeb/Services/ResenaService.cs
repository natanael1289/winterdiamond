using System.Net.Http.Json;
using VeterinariaWeb.Models.Resena;

namespace VeterinariaWeb.Services;

public class ResenaService
{
    private readonly AuthenticatedApiClient _api;

    public ResenaService(AuthenticatedApiClient api)
    {
        _api = api;
    }

    public async Task<List<ResenaResponseDTO>> GetAll()
    {
        return await _api.GetFromJsonAsync<List<ResenaResponseDTO>>(
            "api/Resena") ?? new List<ResenaResponseDTO>();
    }

    public async Task<ResenaResponseDTO?> GetById(int id)
    {
        return await _api.GetFromJsonAsync<ResenaResponseDTO>(
            $"api/Resena/{id}");
    }

    public async Task<List<ResenaResponseDTO>> GetPublicas(int cantidad = 6)
    {
        return await _api.GetFromJsonAsync<List<ResenaResponseDTO>>(
            $"api/Resena/publicas?cantidad={cantidad}")
            ?? new List<ResenaResponseDTO>();
    }

    public async Task<ResenaResponseDTO?> Create(ResenaCreateDTO dto)
    {
        var response = await _api.PostAsJsonAsync("api/Resena", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<ResenaResponseDTO>();
    }

    public async Task<ResenaResponseDTO?> Update(int id, ResenaUpdateDTO dto)
    {
        var response = await _api.PutAsJsonAsync($"api/Resena/{id}", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<ResenaResponseDTO>();
    }

    public async Task Delete(int id)
    {
        var response = await _api.DeleteAsync($"api/Resena/{id}");

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
    }

    // CLIENTE

    public async Task<List<ResenaResponseDTO>> GetMias()
    {
        return await _api.GetFromJsonAsync<List<ResenaResponseDTO>>(
            "api/Resena/mias") ?? new List<ResenaResponseDTO>();
    }

    public async Task<ResenaResponseDTO?> CreateMia(ResenaClienteCreateDTO dto)
    {
        var response = await _api.PostAsJsonAsync(
            "api/Resena/mi-resena", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<ResenaResponseDTO>();
    }

    public async Task<ResenaResponseDTO?> UpdateMia(
        int id, ResenaClienteUpdateDTO dto)
    {
        var response = await _api.PutAsJsonAsync(
            $"api/Resena/mia/{id}", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<ResenaResponseDTO>();
    }

    public async Task DeleteMia(int id)
    {
        var response = await _api.DeleteAsync($"api/Resena/mia/{id}");

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
    }
}
