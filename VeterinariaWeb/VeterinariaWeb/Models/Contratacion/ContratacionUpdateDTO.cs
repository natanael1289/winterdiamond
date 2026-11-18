using System.ComponentModel.DataAnnotations;

namespace VeterinariaWeb.Models.Contratacion;

public class ContratacionUpdateDTO
{
    [Required]
    public DateTime FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    [Range(0.01, 9999999999.99)]
    public decimal Sueldo { get; set; }

    [Required]
    [StringLength(50)]
    public string TipoContrato { get; set; } = string.Empty;
}