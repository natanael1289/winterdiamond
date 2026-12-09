using VeterinariaWeb.Models.Empleado;

namespace VeterinariaWeb.Services;

public class EmpleadoService
{
    private readonly AuthenticatedApiClient _apiClient;

    public EmpleadoService(AuthenticatedApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<List<EmpleadoResponseDTO>> GetAll()
    {
        return await _apiClient.GetFromJsonAsync<List<EmpleadoResponseDTO>>("api/Empleado")
               ?? new List<EmpleadoResponseDTO>();
    }

    public async Task<EmpleadoResponseDTO?> GetById(int id)
    {
        using var response = await _apiClient.GetAsync($"api/Empleado/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<EmpleadoResponseDTO>();
    }

    public async Task<EmpleadoResponseDTO> Create(EmpleadoCreateDTO dto)
    {
        using var response = await _apiClient.PostAsJsonAsync("api/Empleado", dto);

        await VerificarRespuesta(response);

        return await response.Content.ReadFromJsonAsync<EmpleadoResponseDTO>()
               ?? throw new Exception("La API no devolvió el empleado creado.");
    }

    public async Task<EmpleadoResponseDTO> CreateConPerfil(EmpleadoConPerfilCreateDTO dto)
    {
        using var response = await _apiClient.PostAsJsonAsync("api/Empleado/con-perfil", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Error al crear el empleado: {error}");
        }

        var empleado = await response.Content.ReadFromJsonAsync<EmpleadoResponseDTO>();

        return empleado ?? throw new Exception("La API no devolvió el empleado creado.");
    }

    public async Task<EmpleadoResponseDTO?> Update(int id, EmpleadoUpdateDTO dto)
    {
        using var response = await _apiClient.PutAsJsonAsync($"api/Empleado/{id}", dto);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        await VerificarRespuesta(response);

        return await response.Content.ReadFromJsonAsync<EmpleadoResponseDTO>();
    }

    public async Task<EmpleadoResponseDTO?> UpdateConPerfil(int id, EmpleadoConPerfilUpdateDTO dto)
    {
        using var response = await _apiClient.PutAsJsonAsync($"api/Empleado/{id}", dto);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        await VerificarRespuesta(response);

        return await response.Content.ReadFromJsonAsync<EmpleadoResponseDTO>();
    }

    public async Task<bool> Delete(int id)
    {
        try
        {
            await _apiClient.DeleteAsync($"api/Empleado/{id}");
            return true;
        }
        catch (HttpRequestException ex)
            when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return false;
        }
    }

    private static async Task VerificarRespuesta(HttpResponseMessage respuesta)
    {
        if (!respuesta.IsSuccessStatusCode)
        {
            var detalle = await respuesta.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                $"Error de la API ({(int)respuesta.StatusCode}): {detalle}",
                null,
                respuesta.StatusCode);
        }
    }
}