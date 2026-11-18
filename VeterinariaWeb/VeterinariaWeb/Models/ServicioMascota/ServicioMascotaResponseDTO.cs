
namespace VeterinariaWeb.Models.ServicioMascota;

public class ServicioMascotaResponseDTO
{
    public int IdServicioMascota { get; set; }

    public DateTime Fecha { get; set; }

    public decimal Precio { get; set; }

    public string? Observaciones { get; set; }

    public int IdMascota { get; set; }
    public string NombreMascota { get; set; } = string.Empty;

    public int IdServicio { get; set; }
    public string NombreServicio { get; set; } = string.Empty;

    public int IdEmpleado { get; set; }
    public string NombreEmpleado { get; set; } = string.Empty;
}
