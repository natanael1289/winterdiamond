using System.Net.Http;
using System.Net.Http.Json;
using VeterinariaWeb.Models.Cliente;

namespace VeterinariaWeb.Services
{
    public class ClienteService
    {
        private readonly AuthenticatedApiClient _api;

        public ClienteService(AuthenticatedApiClient api)
        {
            _api = api;
        }

        public async Task<List<ClienteResponseDTO>> GetAll()
        {
            return await _api.GetFromJsonAsync<List<ClienteResponseDTO>>(
                "api/Cliente") ?? new List<ClienteResponseDTO>();
        }

        public async Task<ClienteResponseDTO?> GetById(int id)
        {
            return await _api.GetFromJsonAsync<ClienteResponseDTO>(
                $"api/Cliente/{id}");
        }

        public async Task RegistrarParaUsuario(ClienteCreateDTO cliente)
        {
            using var response = await _api.PostAsJsonAsync(
                "api/Cliente/mi-registro", cliente);

            response.EnsureSuccessStatusCode();
        }

        public async Task<ClienteResponseDTO?> GetMiRegistro()
        {
            return await _api.GetFromJsonAsync<ClienteResponseDTO>(
                "api/Cliente/mi-registro");
        }


        public async Task ActualizarMiRegistro(
            ClienteUpdateDTO cliente)
        {
            using var response = await _api.PutAsJsonAsync(
                "api/Cliente/mi-registro", cliente);

            await VerificarRespuesta(response);
        }


        public async Task Crear(ClienteCreateDTO cliente)
        {
            using var response = await _api.PostAsJsonAsync(
                "api/Cliente", cliente);

            response.EnsureSuccessStatusCode();
        }

        public async Task Actualizar(int id, ClienteUpdateDTO cliente)
        {
            using var response = await _api.PutAsJsonAsync(
                $"api/Cliente/{id}", cliente);

            await VerificarRespuesta(response);
        }

        public async Task Eliminar(int id)
        {
            using var response = await _api.DeleteAsync(
                $"api/Cliente/{id}");

            await VerificarRespuesta(response);
        }

        private static async Task VerificarRespuesta(HttpResponseMessage response)
        {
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
}