using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Empleado
{
    public class EmpleadoCreateDTO
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(100)]
        public string Apellido { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Documento { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [StringLength(30)]
        public string Telefono { get; set; } = string.Empty;

        [StringLength(150)]
        [EmailAddress(ErrorMessage = "El correo electrónico no es válido")]
        public string? Mail { get; set; }

        [Required(ErrorMessage = "El cargo es obligatorio")]
        [StringLength(50)]
        public string Cargo { get; set; } = string.Empty;
    }
}