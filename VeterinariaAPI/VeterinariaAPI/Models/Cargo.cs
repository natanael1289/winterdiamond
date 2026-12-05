using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("cargo")]
public class Cargo
{
    [Key] public int IdCargo { get; set; }
    [Required, StringLength(50)] public string Nombre { get; set; } = string.Empty;
    [StringLength(250)] public string? Descripcion { get; set; }
    public bool Activo { get; set; } = true;
    public virtual ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();
}
