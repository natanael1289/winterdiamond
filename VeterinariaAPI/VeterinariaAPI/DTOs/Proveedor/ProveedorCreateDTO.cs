using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Proveedor
{
    public class ProveedorCreateDTO
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(150)]
        public string Nombre { get; set; } = null!;

        [StringLength(30)]
        public string? Telefono { get; set; }

        [StringLength(150)]
        [RegularExpression(
            @"\A(?:[A-Za-z0-9]+(?:[._-][A-Za-z0-9]+)*@[A-Za-z0-9]+(?:[.-][A-Za-z0-9]+)*\.[A-Za-z]{2,})?\z",
            ErrorMessage = "El correo no es válido. Usá el formato nombre@dominio.com, sin espacios ni caracteres especiales.")]
        public string? Mail { get; set; }

        [StringLength(200)]
        public string? Direccion { get; set; }
    }
}