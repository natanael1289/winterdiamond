
using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Usuario;

public class LoginDTO
{
    [Required]
    public string NombreUsuario { get; set; } = null!;

    [Required]
    public string PasswordHash { get; set; } = null!;
}
