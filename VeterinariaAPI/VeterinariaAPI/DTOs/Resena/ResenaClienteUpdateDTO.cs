
using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Resena;

public class ResenaClienteUpdateDTO
{
    public int? IdServicioMascota { get; set; }

    public int? IdConsulta { get; set; }

    [Range(1, 5, ErrorMessage = "La calificacion debe estar entre 1 y 5")]
    public int Calificacion { get; set; }

    [StringLength(1000)]
    public string? Comentario { get; set; }
}
