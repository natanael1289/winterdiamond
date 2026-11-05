using System.Net.Http;
using System.Net.Http.Json;
using VeterinariaWeb.Models.Usuario;

namespace VeterinariaWeb.Services
{
    public class UsuarioAdminService
    {
        private readonly AuthenticatedApiClient _api;

        public UsuarioAdminService(AuthenticatedApiClient api)
        {
            _api = api;
        }

        // Obtener las cuentas de usuario existentes.
        public async Task<List<UsuarioResponseDTO>> GetAll()
        {
            return await _api.GetFromJsonAsync<List<UsuarioResponseDTO>>(
                "api/Usuario") ?? new List<UsuarioResponseDTO>();
        }

        // Vincular una cuenta existente con un cliente.
        public async Task VincularCliente(int idUsuario, int idCliente)
        {
            using var response = await _api.PutAsJsonAsync(
                $"api/Usuario/{idUsuario}/vincular-cliente",
                new VincularClienteRequestDTO
                {
                    IdCliente = idCliente
                });

            if (!response.IsSuccessStatusCode)
            {
                var detalle = await response.Content.ReadAsStringAsync();

                throw new HttpRequestException(
                    $"Error HTTP {(int)response.StatusCode} " +
                    $"({response.StatusCode}). Detalle: {detalle}",
                    null,
                    response.StatusCode);
            }
        }
    }

    public class VincularClienteRequestDTO
    {
        public int IdCliente { get; set; }
    }
}