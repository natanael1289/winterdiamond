
using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Turno;

public class TurnoCreateDTO
{
    [Required(ErrorMessage = "La fecha es obligatoria")]
    public DateTime Fecha { get; set; }

    [Required(ErrorMessage = "La hora es obligatoria")]
    public TimeSpan Hora { get; set; }

    [Required(ErrorMessage = "El estado es obligatorio")]
    [StringLength(30)]
    public string Estado { get; set; } = string.Empty;

    [Required(ErrorMessage = "El tipo de turno es obligatorio")]
    [RegularExpression("^(Consulta|Servicio)$",
        ErrorMessage = "El tipo debe ser Consulta o Servicio")]
    public string TipoTurno { get; set; } = "Consulta";

    [StringLength(300)]
    public string? Motivo { get; set; }

    [Required(ErrorMessage = "La mascota es obligatoria")]
    [Range(1, int.MaxValue, ErrorMessage = "La mascota no es válida")]
    public int IdMascota { get; set; }

    public int? IdServicio { get; set; }

    public int? IdVeterinario { get; set; }
}
