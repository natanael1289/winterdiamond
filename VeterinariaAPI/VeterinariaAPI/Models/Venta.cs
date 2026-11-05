using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("venta")]
[Index("IdCliente", Name = "FK_Venta_Cliente")]
[Index("IdEmpleado", Name = "FK_Venta_Empleado")]
public partial class Venta
{
    [Key]
    public int IdVenta { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Fecha { get; set; }

    [Precision(10)]
    public decimal Total { get; set; }

    public int? IdCliente { get; set; }

    public int IdEmpleado { get; set; }

    [InverseProperty("IdVentaNavigation")]
    public virtual ICollection<Detalleventa> Detalleventa { get; set; } = new List<Detalleventa>();

    [ForeignKey("IdCliente")]
    [InverseProperty("Venta")]
    public virtual Cliente? IdClienteNavigation { get; set; }

    [ForeignKey("IdEmpleado")]
    [InverseProperty("Venta")]
    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;
}
