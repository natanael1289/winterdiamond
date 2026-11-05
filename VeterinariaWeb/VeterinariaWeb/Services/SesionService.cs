
using VeterinariaWeb.Models.Usuario;

namespace VeterinariaWeb.Services
{
    public class SesionService
    {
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
    }
}
