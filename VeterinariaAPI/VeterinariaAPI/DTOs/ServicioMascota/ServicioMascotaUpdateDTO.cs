
using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.ServicioMascota;

public class ServicioMascotaUpdateDTO
{
    public DateTime Fecha { get; set; }

    [Range(0, 9999999999.99)]
    public decimal Precio { get; set; }

    [StringLength(500)]
    public string? Observaciones { get; set; }

    [Range(1, int.MaxValue)]
    public int IdMascota { get; set; }

    [Range(1, int.MaxValue)]
    public int IdServicio { get; set; }

    [Range(1, int.MaxValue)]
    public int IdEmpleado { get; set; }
}
