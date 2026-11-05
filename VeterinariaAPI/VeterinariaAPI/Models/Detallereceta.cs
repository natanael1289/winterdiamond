using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("detallereceta")]
[Index("IdProducto", Name = "FK_DetalleReceta_Producto")]
[Index("IdReceta", Name = "FK_DetalleReceta_Receta")]
public partial class Detallereceta
{
    [Key]
    public int IdDetalleReceta { get; set; }

    public int IdReceta { get; set; }

    public int IdProducto { get; set; }

    public int Cantidad { get; set; }

    [StringLength(100)]
    public string? Dosis { get; set; }

    [StringLength(100)]
    public string? Frecuencia { get; set; }

    [StringLength(100)]
    public string? Duracion { get; set; }

    [ForeignKey("IdProducto")]
    [InverseProperty("Detallereceta")]
    public virtual Producto IdProductoNavigation { get; set; } = null!;

    [ForeignKey("IdReceta")]
    [InverseProperty("Detallereceta")]
    public virtual Receta IdRecetaNavigation { get; set; } = null!;
}
