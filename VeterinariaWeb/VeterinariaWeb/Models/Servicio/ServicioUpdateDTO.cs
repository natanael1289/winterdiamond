using System.ComponentModel.DataAnnotations;

namespace VeterinariaWeb.Models.Servicio;

public class ServicioUpdateDTO
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Descripcion { get; set; }

    [Range(0, 9999999999.99,
        ErrorMessage = "El precio no puede ser negativo.")]
    public decimal Precio { get; set; }
}