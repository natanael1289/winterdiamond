using System.ComponentModel.DataAnnotations;

namespace VeterinariaWeb.Models.Contratacion;

public class ContratacionCreateDTO
{
    public int IdEmpleado { get; set; }

    [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
    public DateTime FechaInicio { get; set; } = DateTime.Today;

    public DateTime? FechaFin { get; set; }

    [Required(ErrorMessage = "El sueldo es obligatorio.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "El sueldo debe ser mayor a cero.")]
    public decimal Sueldo { get; set; }

    [Required(ErrorMessage = "El tipo de contrato es obligatorio.")]
    [StringLength(50, ErrorMessage = "Máximo 50 caracteres.")]
    public string TipoContrato { get; set; } = string.Empty;
}