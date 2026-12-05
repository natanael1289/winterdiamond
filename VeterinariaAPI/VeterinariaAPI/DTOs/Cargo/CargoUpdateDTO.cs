using System.ComponentModel.DataAnnotations;
namespace VeterinariaAPI.DTOs.Cargo;

public class CargoUpdateDTO
{
    [StringLength(250)] public string? Descripcion { get; set; }
    public bool Activo { get; set; } = true;
}
