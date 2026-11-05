using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("serviciomascota")]
[Index("IdEmpleado", Name = "FK_ServicioMascota_Empleado")]
[Index("IdMascota", Name = "FK_ServicioMascota_Mascota")]
[Index("IdServicio", Name = "FK_ServicioMascota_Servicio")]
public partial class Serviciomascota
{
    [Key]
    public int IdServicioMascota { get; set; }

    [Column(TypeName = "date")]
    public DateTime Fecha { get; set; }

    [Precision(10)]
    public decimal Precio { get; set; }

    [StringLength(500)]
    public string? Observaciones { get; set; }

    public int IdMascota { get; set; }

    public int IdServicio { get; set; }

    public int IdEmpleado { get; set; }

    [ForeignKey("IdEmpleado")]
    [InverseProperty("Serviciomascota")]
    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;

    [ForeignKey("IdMascota")]
    [InverseProperty("Serviciomascota")]
    public virtual Mascota IdMascotaNavigation { get; set; } = null!;

    [ForeignKey("IdServicio")]
    [InverseProperty("Serviciomascota")]
    public virtual Servicio IdServicioNavigation { get; set; } = null!;

    [InverseProperty("IdServicioMascotaNavigation")]
    public virtual ICollection<Resena> Resena { get; set; } = new List<Resena>();
}
