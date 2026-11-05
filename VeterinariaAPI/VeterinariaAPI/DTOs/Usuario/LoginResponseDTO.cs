
namespace VeterinariaAPI.DTOs.Usuario;

public class LoginResponseDTO
{
    public string Token { get; set; } = null!;
    public DateTime Expira { get; set; }
    public int IdUsuario { get; set; }
    public string NombreUsuario { get; set; } = null!;
    public string Rol { get; set; } = null!;
    public int? IdCliente { get; set; }
    public int? IdEmpleado { get; set; }
}
