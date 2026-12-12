
using System.ComponentModel.DataAnnotations;

namespace VeterinariaWeb.Models.Proveedor;

public class ProveedorCreateDTO
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(30)]
    public string? Telefono { get; set; }

    [EmailAddress(ErrorMessage = "El formato del correo no es válido")]
    [StringLength(150)]
    public string? Mail { get; set; }

    [StringLength(200)]
    public string? Direccion { get; set; }
}
