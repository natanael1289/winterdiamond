using VeterinariaWeb.Models.Turno;

namespace VeterinariaWeb.Services;

public class TurnoService
{
    private readonly AuthenticatedApiClient _api;

    public TurnoService(AuthenticatedApiClient api)
    {
        _api = api;
    }

    public async Task<List<TurnoResponseDTO>> GetAll()
    {
        return await _api.GetFromJsonAsync<List<TurnoResponseDTO>>("api/Turno")
               ?? new List<TurnoResponseDTO>();
    }

    public async Task<TurnoResponseDTO?> GetById(int id)
    {
        var response = await _api.GetAsync($"api/Turno/{id}");

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<TurnoResponseDTO>();
    }

    public async Task<HttpResponseMessage> Crear(TurnoCreateDTO dto)
    {
        return await _api.PostAsJsonAsync("api/Turno", dto);
    }

    public async Task<HttpResponseMessage> Actualizar(int id, TurnoUpdateDTO dto)
    {
        return await _api.PutAsJsonAsync($"api/Turno/{id}", dto);
    }

    public async Task<HttpResponseMessage> Confirmar(int id)
    {
        return await _api.PutAsync($"api/Turno/{id}/confirmar");
    }

    public async Task<HttpResponseMessage> Eliminar(int id)
    {
        return await _api.DeleteAsync($"api/Turno/{id}");
    }
}