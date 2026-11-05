using System.ComponentModel.DataAnnotations;

namespace VeterinariaWeb.Models.Usuario;

public class UsuarioCreateDTO
{
    [Required(ErrorMessage = "El nombre de usuario es obligatorio")]
    [StringLength(100)]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria")]
    [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres")]
    public string Password { get; set; } = string.Empty;
}
