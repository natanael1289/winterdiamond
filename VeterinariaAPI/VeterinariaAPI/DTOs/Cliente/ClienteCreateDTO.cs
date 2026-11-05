using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Cliente
{
    public class ClienteCreateDTO
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        public string? SegundoNombre { get; set; }


        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(100)]
        public string Apellido { get; set; } = string.Empty;

        public string? SegundoApellido { get; set; }


        [StringLength(20)]
        public string? Documento { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [StringLength(30)]
        public string Telefono { get; set; } = string.Empty;

        [StringLength(150)]
        [EmailAddress(ErrorMessage = "El correo electrónico no es válido")]
        public string? Mail { get; set; }

        [StringLength(200)]
        public string? Direccion { get; set; }
    }
}