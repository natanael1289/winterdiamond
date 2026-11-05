
using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Receta;

public class RecetaCreateDTO
{
    public DateTime Fecha { get; set; }

    [StringLength(500)]
    public string? Indicaciones { get; set; }

    [Range(1, int.MaxValue)]
    public int IdConsulta { get; set; }
}
