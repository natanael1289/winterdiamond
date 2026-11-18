
using System.ComponentModel.DataAnnotations;

namespace VeterinariaWeb.Models.Servicio;

public class ServicioCreateDTO
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "La descripción no puede superar los 300 caracteres.")]
    public string? Descripcion { get; set; }

    [Range(0, 9999999999.99, ErrorMessage = "El precio debe ser mayor o igual a cero.")]
    public decimal Precio { get; set; }
}
