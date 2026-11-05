namespace VeterinariaWeb.Models.Turno;

public class TurnoResponseDTO
{
    public int IdTurno { get; set; }
    public DateTime Fecha { get; set; }
    public TimeOnly? Hora { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string TipoTurno { get; set; } = string.Empty;
    public string? Motivo { get; set; }

    public int IdMascota { get; set; }
    public string? NombreMascota { get; set; }

    public string? NombreCliente { get; set; }

    public int? IdServicio { get; set; }
    public string? NombreServicio { get; set; }

    public int? IdVeterinario { get; set; }
    public string? NombreVeterinario { get; set; }
}