using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("detallecarrito")]
[Index("IdProducto", Name = "FK_DetalleCarrito_Producto")]
[Index("IdCarrito", "IdProducto", Name = "UQ_DetalleCarrito", IsUnique = true)]
public partial class Detallecarrito
{
    [Key]
    public int IdDetalleCarrito { get; set; }

    public int IdCarrito { get; set; }

    public int IdProducto { get; set; }

    public int Cantidad { get; set; }

    [ForeignKey("IdCarrito")]
    [InverseProperty("Detallecarrito")]
    public virtual Carrito IdCarritoNavigation { get; set; } = null!;

    [ForeignKey("IdProducto")]
    [InverseProperty("Detallecarrito")]
    public virtual Producto IdProductoNavigation { get; set; } = null!;
}
