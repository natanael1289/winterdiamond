using System.ComponentModel.DataAnnotations;

namespace VeterinariaWeb.Models.Receta;

public class RecetaCreateDTO
{
    public DateTime Fecha { get; set; } = DateTime.Today;

    [StringLength(500)]
    public string? Indicaciones { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una consulta")]
    public int IdConsulta { get; set; }
}