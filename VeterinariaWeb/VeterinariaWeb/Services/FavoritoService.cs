using System.Net.Http.Json;
using VeterinariaWeb.Models.Favorito;

namespace VeterinariaWeb.Services;

public class FavoritoService
{
    private readonly AuthenticatedApiClient _api;

    public FavoritoService(AuthenticatedApiClient api)
    {
        _api = api;
    }

    public async Task<List<FavoritoResponseDTO>> GetAll()
    {
        return await _api.GetFromJsonAsync<List<FavoritoResponseDTO>>(
            "api/Favorito") ?? new List<FavoritoResponseDTO>();
    }

    public async Task<FavoritoResponseDTO?> GetById(int id)
    {
        return await _api.GetFromJsonAsync<FavoritoResponseDTO>(
            $"api/Favorito/{id}");
    }

    public async Task<FavoritoResponseDTO?> Create(FavoritoCreateDTO dto)
    {
        var response = await _api.PostAsJsonAsync("api/Favorito", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<FavoritoResponseDTO>();
    }

    public async Task<FavoritoResponseDTO?> Update(int id, FavoritoUpdateDTO dto)
    {
        var response = await _api.PutAsJsonAsync($"api/Favorito/{id}", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<FavoritoResponseDTO>();
    }

    public async Task Delete(int id)
    {
        var response = await _api.DeleteAsync($"api/Favorito/{id}");

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
    }

    // CLIENTE

    public async Task<List<FavoritoResponseDTO>> GetMios()
    {
        return await _api.GetFromJsonAsync<List<FavoritoResponseDTO>>(
            "api/Favorito/mios") ?? new List<FavoritoResponseDTO>();
    }

    public async Task<FavoritoResponseDTO?> CreateMio(FavoritoClienteCreateDTO dto)
    {
        var response = await _api.PostAsJsonAsync(
            "api/Favorito/mi-favorito", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<FavoritoResponseDTO>();
    }

    public async Task DeleteMio(int idProducto)
    {
        var response = await _api.DeleteAsync(
            $"api/Favorito/mi-favorito/{idProducto}");

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
    }
}
