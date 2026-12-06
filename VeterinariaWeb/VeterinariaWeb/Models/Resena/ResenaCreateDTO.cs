using System.ComponentModel.DataAnnotations;

namespace VeterinariaWeb.Models.Resena;

public class ResenaCreateDTO
{
    [Range(1, int.MaxValue)]
    public int IdCliente { get; set; }

    public int? IdServicioMascota { get; set; }

    public int? IdConsulta { get; set; }

    [Range(1, 5)]
    public int Calificacion { get; set; }

    [StringLength(1000)]
    public string? Comentario { get; set; }

    public DateTime Fecha { get; set; }
}
