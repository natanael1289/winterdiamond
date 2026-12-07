
using System.Net.Http.Json;
using VeterinariaWeb.Models.Venta;

namespace VeterinariaWeb.Services;

public class VentaService
{
    private readonly AuthenticatedApiClient _api;

    public VentaService(AuthenticatedApiClient api)
    {
        _api = api;
    }

    public async Task<List<VentaResponseDTO>> GetAll()
    {
        return await _api.GetFromJsonAsync<List<VentaResponseDTO>>(
            "api/Venta") ?? new List<VentaResponseDTO>();
    }

    public async Task<VentaResponseDTO?> GetById(int id)
    {
        return await _api.GetFromJsonAsync<VentaResponseDTO>(
            $"api/Venta/{id}");
    }

    public async Task<VentaResponseDTO?> Comprar()
    {
        using var response = await _api.PostAsync(
            "api/Venta/comprar",
            (HttpContent)null!
        );

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<VentaResponseDTO>();
    }
}
