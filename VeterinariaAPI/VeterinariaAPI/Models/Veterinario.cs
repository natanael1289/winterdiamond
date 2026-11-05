using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("veterinario")]
[Index("Matricula", Name = "Matricula", IsUnique = true)]
public partial class Veterinario
{
    [Key]
    public int IdEmpleado { get; set; }

    [StringLength(100)]
    public string? Especialidad { get; set; }

    [StringLength(50)]
    public string? Matricula { get; set; }

    [InverseProperty("IdVeterinarioNavigation")]
    public virtual ICollection<Consulta> Consulta { get; set; } = new List<Consulta>();

    [ForeignKey("IdEmpleado")]
    [InverseProperty("Veterinario")]
    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;

    [InverseProperty("IdVeterinarioNavigation")]
    public virtual ICollection<Turno> Turno { get; set; } = new List<Turno>();

    [InverseProperty("IdVeterinarioNavigation")]
    public virtual ICollection<Vacunacion> Vacunacion { get; set; } = new List<Vacunacion>();
}
