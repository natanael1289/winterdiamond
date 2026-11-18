using System.Net;
using System.Net.Http.Json;
using VeterinariaWeb.Models.Contratacion;

namespace VeterinariaWeb.Services;

public class ContratacionService
{
    private readonly AuthenticatedApiClient _apiClient;

    public ContratacionService(AuthenticatedApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<List<ContratacionResponseDTO>> GetByEmpleado(int idEmpleado)
    {
        return await _apiClient.GetFromJsonAsync<List<ContratacionResponseDTO>>(
            $"api/Contratacion/empleado/{idEmpleado}") ?? new();
    }

    public async Task<ContratacionResponseDTO?> Create(ContratacionCreateDTO dto)
    {
        var response = await _apiClient.PostAsJsonAsync("api/Contratacion", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<ContratacionResponseDTO>();
    }

    public async Task<ContratacionResponseDTO?> Update(
        int id,
        ContratacionUpdateDTO dto)
    {
        using var response = await _apiClient.PutAsJsonAsync(
            $"api/Contratacion/{id}", dto);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        if (!response.IsSuccessStatusCode)
        {
            var detalle = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException(
                $"Error al actualizar la contratación: {detalle}");
        }

        return await response.Content.ReadFromJsonAsync<ContratacionResponseDTO>();
    }
}