using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("contratacion")]
[Index("IdEmpleado", Name = "FK_Contratacion_Empleado")]
public partial class Contratacion
{
    [Key]
    public int IdContratacion { get; set; }

    public int IdEmpleado { get; set; }

    [Column(TypeName = "date")]
    public DateTime FechaInicio { get; set; }

    [Column(TypeName = "date")]
    public DateTime? FechaFin { get; set; }

    [Precision(10)]
    public decimal Sueldo { get; set; }

    [StringLength(50)]
    public string TipoContrato { get; set; } = null!;

    [ForeignKey("IdEmpleado")]
    [InverseProperty("Contratacion")]
    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;
}
