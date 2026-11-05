
namespace VeterinariaAPI.DTOs.Usuario;

public class UsuarioResponseDTO
{
    public int IdUsuario { get; set; }
    public string NombreUsuario { get; set; } = null!;
    public string Rol { get; set; } = null!;
    public int? IdCliente { get; set; }
    public int? IdEmpleado { get; set; }
    public bool Activo { get; set; }
}
