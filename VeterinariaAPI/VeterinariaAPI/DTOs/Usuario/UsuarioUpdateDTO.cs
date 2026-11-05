
using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Usuario;

public class UsuarioUpdateDTO
{
    [Required]
    [StringLength(100)]
    public string NombreUsuario { get; set; } = null!;

    [MinLength(8)]
    public string? PasswordHash { get; set; } = null!;

    [Required]
    [StringLength(30)]
    public string Rol { get; set; } = null!;

    public int? IdCliente { get; set; }

    public int? IdEmpleado { get; set; }

    public bool Activo { get; set; }
}
