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

    // Obtener todos los servicios
    public async Task<List<ServicioResponseDTO>> GetAll()
    {
        return await _api.GetFromJsonAsync<List<ServicioResponseDTO>>(
            "api/Servicio") ?? new List<ServicioResponseDTO>();
    }

    // Obtener un servicio por su ID
    public async Task<ServicioResponseDTO?> GetById(int id)
    {
        return await _api.GetFromJsonAsync<ServicioResponseDTO>(
            $"api/Servicio/{id}");
    }
}