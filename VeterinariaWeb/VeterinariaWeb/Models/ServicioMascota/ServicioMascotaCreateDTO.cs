
using System.ComponentModel.DataAnnotations;

namespace VeterinariaWeb.Models.ServicioMascota;

public class ServicioMascotaCreateDTO
{
    [Required(ErrorMessage = "La fecha es obligatoria.")]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [Range(0, 9999999999.99, ErrorMessage = "El precio debe ser mayor o igual a cero.")]
    public decimal Precio { get; set; }

    [StringLength(500, ErrorMessage = "Las observaciones no pueden superar los 500 caracteres.")]
    public string? Observaciones { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una mascota.")]
    public int IdMascota { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un servicio.")]
    public int IdServicio { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un empleado.")]
    public int IdEmpleado { get; set; }
}
