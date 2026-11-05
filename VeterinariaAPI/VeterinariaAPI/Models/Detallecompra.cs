using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("detallecompra")]
[Index("IdCompra", Name = "FK_DetalleCompra_Compra")]
[Index("IdProducto", Name = "FK_DetalleCompra_Producto")]
public partial class Detallecompra
{
    [Key]
    public int IdDetalleCompra { get; set; }

    public int IdCompra { get; set; }

    public int IdProducto { get; set; }

    public int Cantidad { get; set; }

    [Precision(10)]
    public decimal PrecioCompra { get; set; }

    [Precision(10)]
    public decimal Subtotal { get; set; }

    [ForeignKey("IdCompra")]
    [InverseProperty("Detallecompra")]
    public virtual Compra IdCompraNavigation { get; set; } = null!;

    [ForeignKey("IdProducto")]
    [InverseProperty("Detallecompra")]
    public virtual Producto IdProductoNavigation { get; set; } = null!;
}
