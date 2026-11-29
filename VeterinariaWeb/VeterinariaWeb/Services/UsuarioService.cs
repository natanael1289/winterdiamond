using System.Net.Http.Json;
using VeterinariaWeb.Models.Usuario;

namespace VeterinariaWeb.Services;

public class UsuarioService
{
    private readonly AuthenticatedApiClient _apiClient;

    public UsuarioService(AuthenticatedApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    // INICIAR SESIÓN (No requiere token de autenticación previo)
    public async Task<LoginResponseDTO?> Login(LoginDTO dto)
    {
        var datos = new
        {
            NombreUsuario = dto.NombreUsuario,
            PasswordHash = dto.Password
        };

        using var respuesta = await _apiClient.PostAsJsonAsync("api/Usuario/Login", datos);

        if (!respuesta.IsSuccessStatusCode)
            return null;

        return await respuesta.Content.ReadFromJsonAsync<LoginResponseDTO>();
    }

    // REGISTRAR UNA CUENTA DE CLIENTE (Petición anónima)
    public async Task<(bool Exito, string Mensaje)> RegistrarCliente(UsuarioCreateDTO dto)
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

            using var respuesta = await _apiClient.PostAsJsonAsync("api/Usuario/registro", datos);

            if (respuesta.IsSuccessStatusCode)
                return (true, "La cuenta se creó correctamente.");

            var mensajeError = await respuesta.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(mensajeError))
            {
                mensajeError = $"Error HTTP {(int)respuesta.StatusCode}.";
            }

            return (false, $"No se pudo registrar la cuenta: {mensajeError}");
        }
        catch (HttpRequestException)
        {
            return (false, "No se pudo conectar con la API. Verificá que VeterinariaAPI esté ejecutándose.");
        }
        catch (Exception)
        {
            return (false, "Ocurrió un error inesperado al registrar la cuenta.");
        }
    }

    // LISTAR TODOS LOS USUARIOS (Requiere token)
    public async Task<List<UsuarioResponseDTO>> GetAll()
    {
        using var respuesta = await _apiClient.GetAsync("api/Usuario");

        if (!respuesta.IsSuccessStatusCode)
        {
            var detalle = await respuesta.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                $"Error al obtener usuarios. HTTP {(int)respuesta.StatusCode}: {detalle}"
            );
        }

        var usuarios = await respuesta.Content.ReadFromJsonAsync<List<UsuarioResponseDTO>>();

        return usuarios ?? new List<UsuarioResponseDTO>();
    }

    // CAMBIAR EL ROL DE UN USUARIO (Requiere token)
    public async Task<(bool Exito, string Mensaje)> CambiarRol(int idUsuario, string nuevoRol)
    {
        try
        {
            var cuerpo = new { Rol = nuevoRol };
            using var respuesta = await _apiClient.PutAsJsonAsync($"api/Usuario/{idUsuario}/rol", cuerpo);

            if (respuesta.IsSuccessStatusCode)
            {
                return (true, "El rol se actualizó correctamente.");
            }

            var mensajeError = await respuesta.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(mensajeError))
            {
                mensajeError = $"Error HTTP {(int)respuesta.StatusCode}.";
            }

            return (false, $"No se pudo cambiar el rol: {mensajeError}");
        }
        catch (HttpRequestException ex)
        {
            return (false, $"Error de conexión: {ex.Message}");
        }
    }
}