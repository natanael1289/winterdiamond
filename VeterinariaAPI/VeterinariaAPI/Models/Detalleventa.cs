using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("detalleventa")]
[Index("IdProducto", Name = "FK_DetalleVenta_Producto")]
[Index("IdVenta", Name = "FK_DetalleVenta_Venta")]
public partial class Detalleventa
{
    [Key]
    public int IdDetalleVenta { get; set; }

    public int IdVenta { get; set; }

    public int IdProducto { get; set; }

    public int Cantidad { get; set; }

    [Precision(10)]
    public decimal PrecioVenta { get; set; }

    [Precision(10)]
    public decimal Subtotal { get; set; }

    [ForeignKey("IdProducto")]
    [InverseProperty("Detalleventa")]
    public virtual Producto IdProductoNavigation { get; set; } = null!;

    [ForeignKey("IdVenta")]
    [InverseProperty("Detalleventa")]
    public virtual Venta IdVentaNavigation { get; set; } = null!;
}
