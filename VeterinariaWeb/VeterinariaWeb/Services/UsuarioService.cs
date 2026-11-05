
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Components.Authorization;
using VeterinariaWeb.Models.Usuario;

namespace VeterinariaWeb.Services
{
    public class UsuarioService
    {
        private readonly HttpClient _http;
        private readonly AuthenticationStateProvider _authStateProvider;

        public UsuarioService(
            HttpClient http,
            AuthenticationStateProvider authStateProvider)
        {
            _http = http;
            _authStateProvider = authStateProvider;
        }

        // PREPARAR UNA SOLICITUD CON EL TOKEN DEL USUARIO
        private async Task<HttpRequestMessage> CrearSolicitudAutenticada(
            HttpMethod metodo,
            string url)
        {
            var solicitud = new HttpRequestMessage(metodo, url);

            var estado = await _authStateProvider
                .GetAuthenticationStateAsync();

            var token = estado.User
                .FindFirst("access_token")?.Value;

            if (!string.IsNullOrWhiteSpace(token))
            {
                solicitud.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            return solicitud;
        }

        // INICIAR SESIÓN
        public async Task<LoginResponseDTO?> Login(LoginDTO dto)
        {
            var datos = new
            {
                NombreUsuario = dto.NombreUsuario,
                PasswordHash = dto.Password
            };

            using var respuesta = await _http.PostAsJsonAsync(
                "api/Usuario/Login",
                datos
            );

            if (!respuesta.IsSuccessStatusCode)
                return null;

            return await respuesta.Content
                .ReadFromJsonAsync<LoginResponseDTO>();
        }

        // REGISTRAR UNA CUENTA DE CLIENTE
        public async Task<(bool Exito, string Mensaje)> RegistrarCliente(
            UsuarioCreateDTO dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.NombreUsuario))
                    return (false, "Ingresá un nombre de usuario.");

                if (string.IsNullOrWhiteSpace(dto.Password))
                    return (false, "Ingresá una contraseña.");

                var datos = new
                {
                    NombreUsuario = dto.NombreUsuario.Trim(),
                    PasswordHash = dto.Password,
                    Rol = "Cliente",
                    IdCliente = (int?)null,
                    IdEmpleado = (int?)null
                };

                using var respuesta = await _http.PostAsJsonAsync(
                    "api/Usuario/registro",
                    datos
                );

                if (respuesta.IsSuccessStatusCode)
                    return (true, "La cuenta se creó correctamente.");

                var mensajeError =
                    await respuesta.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(mensajeError))
                {
                    mensajeError =
                        $"Error HTTP {(int)respuesta.StatusCode}.";
                }

                return (false,
                    $"No se pudo registrar la cuenta: {mensajeError}");
            }
            catch (HttpRequestException)
            {
                return (false,
                    "No se pudo conectar con la API. Verificá que VeterinariaAPI esté ejecutándose.");
            }
            catch (Exception)
            {
                return (false,
                    "Ocurrió un error inesperado al registrar la cuenta.");
            }
        }

        // LISTAR TODOS LOS USUARIOS
        public async Task<List<UsuarioResponseDTO>> GetAll()
        {
            using var solicitud = await CrearSolicitudAutenticada(
                HttpMethod.Get,
                "api/Usuario"
            );

            using var respuesta = await _http.SendAsync(solicitud);

            if (!respuesta.IsSuccessStatusCode)
            {
                var detalle =
                    await respuesta.Content.ReadAsStringAsync();

                throw new HttpRequestException(
                    $"Error al obtener usuarios. " +
                    $"HTTP {(int)respuesta.StatusCode}: {detalle}"
                );
            }

            var usuarios = await respuesta.Content
                .ReadFromJsonAsync<List<UsuarioResponseDTO>>();

            return usuarios ?? new List<UsuarioResponseDTO>();
        }

        // CAMBIAR EL ROL DE UN USUARIO
        public async Task<(bool Exito, string Mensaje)> CambiarRol(
            int idUsuario,
            string nuevoRol)
        {
            try
            {
                using var solicitud = await CrearSolicitudAutenticada(
                    HttpMethod.Put,
                    $"api/Usuario/{idUsuario}/rol"
                );

                solicitud.Content = JsonContent.Create(new
                {
                    Rol = nuevoRol
                });

                using var respuesta = await _http.SendAsync(solicitud);

                if (respuesta.IsSuccessStatusCode)
                {
                    return (true,
                        "El rol se actualizó correctamente.");
                }

                var mensajeError =
                    await respuesta.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(mensajeError))
                {
                    mensajeError =
                        $"Error HTTP {(int)respuesta.StatusCode}.";
                }

                return (false,
                    $"No se pudo cambiar el rol: {mensajeError}");
            }
            catch (HttpRequestException ex)
            {
                return (false,
                    $"Error de conexión: {ex.Message}");
            }
        }
    }
}
