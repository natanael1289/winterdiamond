
using System.Net.Http.Json;
using VeterinariaWeb.Models.Compra;

namespace VeterinariaWeb.Services;

public class CompraService
{
    private readonly AuthenticatedApiClient _api;

    public CompraService(AuthenticatedApiClient api)
    {
        _api = api;
    }

    public async Task<List<CompraResponseDTO>> GetAll()
    {
        return await _api.GetFromJsonAsync<List<CompraResponseDTO>>(
            "api/Compra") ?? new List<CompraResponseDTO>();
    }

    public async Task<CompraResponseDTO?> GetById(int id)
    {
        return await _api.GetFromJsonAsync<CompraResponseDTO>(
            $"api/Compra/{id}");
    }

    public async Task<CompraResponseDTO?> Create(CompraCreateDTO dto)
    {
        var response = await _api.PostAsJsonAsync(
            "api/Compra", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<CompraResponseDTO>();
    }

    public async Task<CompraResponseDTO?> Reponer(CompraReposicionCreateDTO dto)
    {
        var response = await _api.PostAsJsonAsync(
            "api/Compra/reposicion", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<CompraResponseDTO>();
    }

    public async Task<CompraResponseDTO?> Update(
        int id, CompraUpdateDTO dto)
    {
        var response = await _api.PutAsJsonAsync(
            $"api/Compra/{id}", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<CompraResponseDTO>();
    }

    public async Task Delete(int id)
    {
        var response = await _api.DeleteAsync(
            $"api/Compra/{id}");

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
    }
}
