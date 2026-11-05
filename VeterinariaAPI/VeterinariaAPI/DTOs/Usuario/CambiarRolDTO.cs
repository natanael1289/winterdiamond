using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Usuario
{
    public class CambiarRolDTO
    {
        [Required(ErrorMessage = "El rol es obligatorio")]
        public string Rol { get; set; } = string.Empty;
    }
}