using VeterinariaWeb.Models.Usuario;

namespace VeterinariaWeb.Services;

public class CuentaEmpleadoService
{
    private readonly AuthenticatedApiClient _apiClient;

    public CuentaEmpleadoService(AuthenticatedApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<List<UsuarioResponseDTO>> GetAll()
    {
        using var respuesta = await _apiClient.GetAsync("api/Usuario");

        if (!respuesta.IsSuccessStatusCode)
        {
            var detalle = await respuesta.Content.ReadAsStringAsync();
            throw new HttpRequestException(
                $"Error al obtener usuarios: {detalle}",
                null,
                respuesta.StatusCode);
        }

        return await respuesta.Content.ReadFromJsonAsync<List<UsuarioResponseDTO>>()
               ?? new List<UsuarioResponseDTO>();
    }

    public async Task CrearCuenta(CrearCuentaEmpleadoDTO dto)
    {
        using var respuesta = await _apiClient.PostAsJsonAsync("api/Usuario", dto);

        if (!respuesta.IsSuccessStatusCode)
        {
            var detalle = await respuesta.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                $"Error al crear la cuenta ({(int)respuesta.StatusCode}): {detalle}",
                null,
                respuesta.StatusCode);
        }
    }
}