using System.Net.Http.Json;
using VeterinariaWeb.Models.Cargo;

namespace VeterinariaWeb.Services;

public class CargoService
{
    private readonly AuthenticatedApiClient _api;
    public CargoService(AuthenticatedApiClient api) => _api = api;
    public async Task<List<CargoResponseDTO>> GetAll() =>
        await _api.GetFromJsonAsync<List<CargoResponseDTO>>("api/Cargo") ?? new();
    public async Task Create(CargoCreateDTO dto)
    {
        using var response = await _api.PostAsJsonAsync("api/Cargo", dto);
        await Verificar(response);
    }
    public async Task Update(int id, CargoUpdateDTO dto)
    {
        using var response = await _api.PutAsJsonAsync($"api/Cargo/{id}", dto);
        await Verificar(response);
    }
    private static async Task Verificar(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException(await response.Content.ReadAsStringAsync(), null, response.StatusCode);
    }
}
