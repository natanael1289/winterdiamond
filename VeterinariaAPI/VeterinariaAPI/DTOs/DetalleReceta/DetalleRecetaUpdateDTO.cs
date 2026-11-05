
using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.DetalleReceta;

public class DetalleRecetaUpdateDTO
{
    [Range(1, int.MaxValue)]
    public int IdReceta { get; set; }

    [Range(1, int.MaxValue)]
    public int IdProducto { get; set; }

    [Range(1, int.MaxValue)]
    public int Cantidad { get; set; }

    [StringLength(100)]
    public string? Dosis { get; set; }

    [StringLength(100)]
    public string? Frecuencia { get; set; }

    [StringLength(100)]
    public string? Duracion { get; set; }
}
