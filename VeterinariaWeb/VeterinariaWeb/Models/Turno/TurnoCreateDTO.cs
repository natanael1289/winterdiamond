using System.ComponentModel.DataAnnotations;

namespace VeterinariaWeb.Models.Turno;

public class TurnoCreateDTO
{
    [Required(ErrorMessage = "La fecha es obligatoria")]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "La hora es obligatoria")]
    public TimeSpan Hora { get; set; }

    [Required(ErrorMessage = "El estado es obligatorio")]
    public string Estado { get; set; } = "Pendiente";

    [Required(ErrorMessage = "El tipo de turno es obligatorio")]
    public string TipoTurno { get; set; } = "Consulta";

    [StringLength(300, ErrorMessage = "El motivo no puede superar los 300 caracteres")]
    public string? Motivo { get; set; }

    [Required(ErrorMessage = "Debés seleccionar una mascota")]
    [Range(1, int.MaxValue, ErrorMessage = "Seleccioná una mascota válida")]
    public int IdMascota { get; set; }

    public int? IdServicio { get; set; }

    public int? IdVeterinario { get; set; }
}