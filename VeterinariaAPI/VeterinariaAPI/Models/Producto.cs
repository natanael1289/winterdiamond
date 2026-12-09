using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("producto")]
[Index("IdCategoria", Name = "FK_Producto_Categoria")]
public partial class Producto
{
    [Key]
    public int IdProducto { get; set; }

    [StringLength(150)]
    public string Nombre { get; set; } = null!;

    [StringLength(500)]
    public string? Descripcion { get; set; }

    [Precision(10)]
    public decimal CostoCompra { get; set; }

    [Precision(10)]
    public decimal PrecioVenta { get; set; }

    public int Stock { get; set; }    

    public int StockMinimo { get; set; } = 5;

    public int DiasEntregaProveedor { get; set; } = 3;

    public int IdCategoria { get; set; }

    [StringLength(500)]
    public string? ImageUrl { get; set; } = string.Empty;

    [StringLength(255)]
    public string? ImageKey { get; set; } = string.Empty;

    [InverseProperty("IdProductoNavigation")]
    public virtual ICollection<Detallecarrito> Detallecarrito { get; set; } = new List<Detallecarrito>();

    [InverseProperty("IdProductoNavigation")]
    public virtual ICollection<Detallecompra> Detallecompra { get; set; } = new List<Detallecompra>();

    [InverseProperty("IdProductoNavigation")]
    public virtual ICollection<Detallereceta> Detallereceta { get; set; } = new List<Detallereceta>();

    [InverseProperty("IdProductoNavigation")]
    public virtual ICollection<Detalleventa> Detalleventa { get; set; } = new List<Detalleventa>();

    [InverseProperty("IdProductoNavigation")]
    public virtual ICollection<Favorito> Favorito { get; set; } = new List<Favorito>();

    [ForeignKey("IdCategoria")]
    [InverseProperty("Producto")]
    public virtual Categoriaproducto IdCategoriaNavigation { get; set; } = null!;
}
