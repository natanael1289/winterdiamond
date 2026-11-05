
using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Servicio;

public class ServicioCreateDTO
{
    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(300)]
    public string? Descripcion { get; set; }

    [Range(0, 9999999999.99)]
    public decimal Precio { get; set; }
}
