using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Turno;

// El cliente no puede enviar el estado ni el identificador del dueño.
public class TurnoClienteCreateDTO
{
    [Range(1, int.MaxValue)]
    public int IdMascota { get; set; }

    [Required]
    public DateTime? Fecha { get; set; }

    [Required]
    public TimeSpan? Hora { get; set; }

    [Required]
    public string TipoTurno { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int? IdVeterinario { get; set; }

    [Range(1, int.MaxValue)]
    public int? IdServicio { get; set; }

    [StringLength(300)]
    public string? Motivo { get; set; }
}
