using VeterinariaWeb.Models.Servicio;

namespace VeterinariaWeb.Services;

public class ServicioService
{
    private readonly AuthenticatedApiClient _api;

    public ServicioService(AuthenticatedApiClient api)
    {
        _api = api;
    }

    public async Task<List<ServicioResponseDTO>> GetAll()
    {
        return await _api.GetFromJsonAsync<List<ServicioResponseDTO>>("api/Servicio")
               ?? new List<ServicioResponseDTO>();
    }
}