using System.ComponentModel.DataAnnotations;
namespace VeterinariaWeb.Models.Cargo;

public class CargoCreateDTO
{
    [Required(ErrorMessage = "Ingresá el nombre del cargo."), StringLength(50)]
    public string Nombre { get; set; } = string.Empty;
    [StringLength(250)] public string? Descripcion { get; set; }
}
