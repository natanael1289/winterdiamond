using System.Net.Http.Json;
using VeterinariaWeb.Models.Proveedor;

namespace VeterinariaWeb.Services;

public class ProveedorService
{
    private readonly AuthenticatedApiClient _api;

    public ProveedorService(AuthenticatedApiClient api)
    {
        _api = api;
    }

    public async Task<List<ProveedorResponseDTO>> GetAll()
    {
        return await _api.GetFromJsonAsync<List<ProveedorResponseDTO>>(
            "api/Proveedor") ?? new List<ProveedorResponseDTO>();
    }

    public async Task<ProveedorResponseDTO?> GetById(int id)
    {
        return await _api.GetFromJsonAsync<ProveedorResponseDTO>(
            $"api/Proveedor/{id}");
    }

    public async Task<ProveedorResponseDTO?> Create(
        ProveedorCreateDTO dto)
    {
        var response = await _api.PostAsJsonAsync(
            "api/Proveedor", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<ProveedorResponseDTO>();
    }

    public async Task<ProveedorResponseDTO?> Update(
        int id, ProveedorUpdateDTO dto)
    {
        var response = await _api.PutAsJsonAsync(
            $"api/Proveedor/{id}", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<ProveedorResponseDTO>();
    }

    public async Task Delete(int id)
    {
        var response = await _api.DeleteAsync(
            $"api/Proveedor/{id}");

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
    }
}
