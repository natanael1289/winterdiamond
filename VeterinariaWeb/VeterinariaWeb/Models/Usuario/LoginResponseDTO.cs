
namespace VeterinariaWeb.Models.Usuario
{
    public class LoginResponseDTO
    {
        public string Token { get; set; } = string.Empty;
        public DateTime Expira { get; set; }
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public int? IdCliente { get; set; }
        public int? IdEmpleado { get; set; }
    }
}
