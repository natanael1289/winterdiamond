
using System.Net.Http.Json;
using VeterinariaWeb.Models.Vacuna;

namespace VeterinariaWeb.Services;

public class VacunaService
{
    private readonly AuthenticatedApiClient _api;

    public VacunaService(AuthenticatedApiClient api)
    {
        _api = api;
    }

    public async Task<List<VacunaResponseDTO>> GetAll()
    {
        return await _api.GetFromJsonAsync<List<VacunaResponseDTO>>(
            "api/Vacuna") ?? new List<VacunaResponseDTO>();
    }

    public async Task<VacunaResponseDTO?> GetById(int id)
    {
        return await _api.GetFromJsonAsync<VacunaResponseDTO>(
            $"api/Vacuna/{id}");
    }

    public async Task<VacunaResponseDTO?> Create(VacunaCreateDTO dto)
    {
        var response = await _api.PostAsJsonAsync(
            "api/Vacuna", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<VacunaResponseDTO>();
    }

    public async Task<VacunaResponseDTO?> Update(
        int id, VacunaUpdateDTO dto)
    {
        var response = await _api.PutAsJsonAsync(
            $"api/Vacuna/{id}", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<VacunaResponseDTO>();
    }

    public async Task Delete(int id)
    {
        var response = await _api.DeleteAsync(
            $"api/Vacuna/{id}");

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
    }
}
