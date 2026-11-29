
using System.Net.Http.Json;
using VeterinariaWeb.Models.DetalleCompra;

namespace VeterinariaWeb.Services;

public class DetalleCompraService
{
    private readonly AuthenticatedApiClient _api;

    public DetalleCompraService(AuthenticatedApiClient api)
    {
        _api = api;
    }

    public async Task<List<DetalleCompraResponseDTO>> GetAll()
    {
        return await _api.GetFromJsonAsync<List<DetalleCompraResponseDTO>>(
            "api/DetalleCompra") ?? new List<DetalleCompraResponseDTO>();
    }

    public async Task<DetalleCompraResponseDTO?> GetById(int id)
    {
        return await _api.GetFromJsonAsync<DetalleCompraResponseDTO>(
            $"api/DetalleCompra/{id}");
    }

    public async Task<DetalleCompraResponseDTO?> Create(
        DetalleCompraCreateDTO dto)
    {
        var response = await _api.PostAsJsonAsync(
            "api/DetalleCompra", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<DetalleCompraResponseDTO>();
    }

    public async Task<DetalleCompraResponseDTO?> Update(
        int id, DetalleCompraUpdateDTO dto)
    {
        var response = await _api.PutAsJsonAsync(
            $"api/DetalleCompra/{id}", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<DetalleCompraResponseDTO>();
    }

    public async Task Delete(int id)
    {
        var response = await _api.DeleteAsync(
            $"api/DetalleCompra/{id}");

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
    }
}
