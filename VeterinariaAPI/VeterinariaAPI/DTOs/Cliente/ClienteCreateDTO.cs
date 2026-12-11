using System.ComponentModel.DataAnnotations;
using VeterinariaAPI.Validaciones;

namespace VeterinariaAPI.DTOs.Cliente
{
    public class ClienteCreateDTO : IValidatableObject
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        public string? SegundoNombre { get; set; }


        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(100)]
        public string Apellido { get; set; } = string.Empty;

        public string? SegundoApellido { get; set; }


        [StringLength(40)]
        public string? Documento { get; set; }

        [StringLength(20)]
        public string? TipoDocumento { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [StringLength(30)]
        public string Telefono { get; set; } = string.Empty;

        [StringLength(150)]
        [RegularExpression(
            @"\A(?:[A-Za-z0-9]+(?:[._-][A-Za-z0-9]+)*@[A-Za-z0-9]+(?:[.-][A-Za-z0-9]+)*\.[A-Za-z]{2,})?\z",
            ErrorMessage = "El correo no es válido. Usá el formato nombre@dominio.com, sin espacios ni caracteres especiales.")]
        public string? Mail { get; set; }

        [StringLength(200)]
        public string? Direccion { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            foreach (var error in DocumentoValidator.Validar(TipoDocumento, Documento))
                yield return new ValidationResult(error, new[] { nameof(Documento) });
        }
    }
}
