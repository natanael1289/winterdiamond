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
        [RegularExpression(
            @"\A(?:[A-Za-z0-9]+(?:[._-][A-Za-z0-9]+)*@[A-Za-z0-9]+(?:[.-][A-Za-z0-9]+)*\.[A-Za-z]{2,})?\z",
            ErrorMessage = "El correo no es válido. Usá el formato nombre@dominio.com, sin espacios ni caracteres especiales.")]
        public string? Mail { get; set; }

        [Required(ErrorMessage = "El cargo es obligatorio")]
        [StringLength(50)]
        public string Cargo { get; set; } = string.Empty;
    }
}