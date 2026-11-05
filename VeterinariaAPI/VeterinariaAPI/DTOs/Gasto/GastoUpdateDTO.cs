
using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Gasto;

public class GastoUpdateDTO
{
    public DateTime Fecha { get; set; }

    [Required]
    [StringLength(200)]
    public string Concepto { get; set; } = null!;

    [Range(0.01, 9999999999.99)]
    public decimal Importe { get; set; }

    [Required]
    [StringLength(100)]
    public string TipoGasto { get; set; } = null!;
}
