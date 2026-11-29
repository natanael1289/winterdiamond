using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("compra")]
[Index("IdProveedor", Name = "FK_Compra_Proveedor")]
public partial class Compra
{
    [Key]
    public int IdCompra { get; set; }

    [Column(TypeName = "date")]
    public DateTime Fecha { get; set; }

    [Precision(10)]
    public decimal Total { get; set; }

    public int IdProveedor { get; set; }    

    [InverseProperty("IdCompraNavigation")]
    public virtual ICollection<Detallecompra> Detallecompra { get; set; } = new List<Detallecompra>();    

    [ForeignKey("IdProveedor")]
    [InverseProperty("Compra")]
    public virtual Proveedor IdProveedorNavigation { get; set; } = null!;
}
