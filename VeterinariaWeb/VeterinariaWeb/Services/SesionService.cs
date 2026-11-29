
//using VeterinariaWeb.Models.Usuario;

//namespace VeterinariaWeb.Services
//{
//    public class SesionService
//    {
//        public string Token { get; private set; } = string.Empty;
//        public string NombreUsuario { get; private set; } = string.Empty;
//        public string Rol { get; private set; } = string.Empty;

//        public int? IdCliente { get; private set; }
//        public int? IdEmpleado { get; private set; }

//        public bool EstaIniciada =>
//            !string.IsNullOrWhiteSpace(Token);

//        public void IniciarSesion(LoginResponseDTO usuario)
//        {
//            Token = usuario.Token;
//            NombreUsuario = usuario.NombreUsuario;
//            Rol = usuario.Rol;
//            IdCliente = usuario.IdCliente;
//            IdEmpleado = usuario.IdEmpleado;
//        }

//        public void CerrarSesion()
//        {
//            Token = string.Empty;
//            NombreUsuario = string.Empty;
//            Rol = string.Empty;
//            IdCliente = null;
//            IdEmpleado = null;
//        }
//    }
//}

using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;
using VeterinariaWeb.Models.Usuario;

namespace VeterinariaWeb.Services
{
    public class SesionService
    {
        private readonly AuthenticationStateProvider _authStateProvider;

        public SesionService(AuthenticationStateProvider authStateProvider)
        {
            _authStateProvider = authStateProvider;
        }

        public string Token { get; private set; } = string.Empty;
        public string NombreUsuario { get; private set; } = string.Empty;
        public string Rol { get; private set; } = string.Empty;

        public int? IdCliente { get; private set; }
        public int? IdEmpleado { get; private set; }

        public bool EstaIniciada =>
            !string.IsNullOrWhiteSpace(Token);

        public void IniciarSesion(LoginResponseDTO usuario)
        {
            Token = usuario.Token;
            NombreUsuario = usuario.NombreUsuario;
            Rol = usuario.Rol;
            IdCliente = usuario.IdCliente;
            IdEmpleado = usuario.IdEmpleado;
        }

        public void CerrarSesion()
        {
            Token = string.Empty;
            NombreUsuario = string.Empty;
            Rol = string.Empty;
            IdCliente = null;
            IdEmpleado = null;
        }

        // Consultar la autenticación real de Blazor
        public async Task<bool> EstaIniciadaAsync()
        {
            var estado = await _authStateProvider.GetAuthenticationStateAsync();

            return estado.User.Identity?.IsAuthenticated == true;
        }

        public async Task<bool> EsClienteAsync()
        {
            var estado = await _authStateProvider.GetAuthenticationStateAsync();

            return estado.User.Identity?.IsAuthenticated == true
                && estado.User.IsInRole("Cliente");
        }

        public async Task<int?> ObtenerIdClienteAsync()
        {
            var estado = await _authStateProvider.GetAuthenticationStateAsync();

            var id = estado.User.FindFirstValue("IdCliente");

            return int.TryParse(id, out var idCliente)
                ? idCliente
                : null;
        }
    }
}
