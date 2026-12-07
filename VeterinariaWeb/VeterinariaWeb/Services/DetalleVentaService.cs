
using System.Net.Http.Json;
using VeterinariaWeb.Models.DetalleVenta;

namespace VeterinariaWeb.Services;

public class DetalleVentaService
{
    private readonly AuthenticatedApiClient _api;

    public DetalleVentaService(AuthenticatedApiClient api)
    {
        _api = api;
    }

    public async Task<List<DetalleVentaResponseDTO>> GetAll()
    {
        return await _api.GetFromJsonAsync<List<DetalleVentaResponseDTO>>(
            "api/DetalleVenta") ?? new List<DetalleVentaResponseDTO>();
    }

    public async Task<DetalleVentaResponseDTO?> GetById(int id)
    {
        return await _api.GetFromJsonAsync<DetalleVentaResponseDTO>(
            $"api/DetalleVenta/{id}");
    }
}
