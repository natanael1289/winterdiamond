
using System.Net.Http.Json;
using VeterinariaWeb.Models.CategoriaProducto;

namespace VeterinariaWeb.Services;

public class CategoriaProductoService
{
    private readonly AuthenticatedApiClient _api;

    public CategoriaProductoService(AuthenticatedApiClient api)
    {
        _api = api;
    }

    public async Task<List<CategoriaProductoResponseDTO>> GetAll()
    {
        return await _api.GetFromJsonAsync<List<CategoriaProductoResponseDTO>>(
            "api/CategoriaProducto") ?? new List<CategoriaProductoResponseDTO>();
    }

    public async Task<CategoriaProductoResponseDTO?> GetById(int id)
    {
        return await _api.GetFromJsonAsync<CategoriaProductoResponseDTO>(
            $"api/CategoriaProducto/{id}");
    }

    public async Task<CategoriaProductoResponseDTO?> Create(
        CategoriaProductoCreateDTO dto)
    {
        var response = await _api.PostAsJsonAsync(
            "api/CategoriaProducto", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<CategoriaProductoResponseDTO>();
    }

    public async Task<CategoriaProductoResponseDTO?> Update(
        int id, CategoriaProductoUpdateDTO dto)
    {
        var response = await _api.PutAsJsonAsync(
            $"api/CategoriaProducto/{id}", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<CategoriaProductoResponseDTO>();
    }

    public async Task Delete(int id)
    {
        var response = await _api.DeleteAsync(
            $"api/CategoriaProducto/{id}");

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
    }
}
