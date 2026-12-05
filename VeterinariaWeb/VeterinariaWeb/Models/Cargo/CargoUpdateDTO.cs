using System.ComponentModel.DataAnnotations;
namespace VeterinariaWeb.Models.Cargo;

public class CargoUpdateDTO
{
    [StringLength(250)] public string? Descripcion { get; set; }
    public bool Activo { get; set; } = true;
}
