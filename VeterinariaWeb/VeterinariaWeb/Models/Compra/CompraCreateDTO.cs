
using System.ComponentModel.DataAnnotations;

namespace VeterinariaWeb.Models.Compra;

public class CompraCreateDTO
{
    [Required(ErrorMessage = "La fecha es obligatoria")]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [Range(0, 9999999999.99,
        ErrorMessage = "El total no puede ser negativo")]
    public decimal Total { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "Debés seleccionar un proveedor")]
    public int IdProveedor { get; set; }
}
