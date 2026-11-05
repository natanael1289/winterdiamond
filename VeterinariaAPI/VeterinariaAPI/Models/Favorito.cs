using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("favorito")]
[Index("IdProducto", Name = "FK_Favorito_Producto")]
[Index("IdCliente", "IdProducto", Name = "UQ_Favorito", IsUnique = true)]
public partial class Favorito
{
    [Key]
    public int IdFavorito { get; set; }

    public int IdCliente { get; set; }

    public int IdProducto { get; set; }

    [ForeignKey("IdCliente")]
    [InverseProperty("Favorito")]
    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    [ForeignKey("IdProducto")]
    [InverseProperty("Favorito")]
    public virtual Producto IdProductoNavigation { get; set; } = null!;
}
