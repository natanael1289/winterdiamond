using System.ComponentModel.DataAnnotations;

namespace VeterinariaWeb.Models.Gasto;

public class GastoCreateDTO
{
    public DateTime Fecha { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "El concepto es obligatorio")]
    [StringLength(200)]
    public string Concepto { get; set; } = string.Empty;

    [Range(0.01, 9999999999.99, ErrorMessage = "El importe debe ser mayor a cero")]
    public decimal Importe { get; set; }

    [Required(ErrorMessage = "El tipo de gasto es obligatorio")]
    [StringLength(100)]
    public string TipoGasto { get; set; } = string.Empty;
}
