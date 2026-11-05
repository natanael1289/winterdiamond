using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("carrito")]
[Index("IdCliente", Name = "IdCliente", IsUnique = true)]
public partial class Carrito
{
    [Key]
    public int IdCarrito { get; set; }

    public int IdCliente { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime FechaCreacion { get; set; }

    [InverseProperty("IdCarritoNavigation")]
    public virtual ICollection<Detallecarrito> Detallecarrito { get; set; } = new List<Detallecarrito>();

    [ForeignKey("IdCliente")]
    [InverseProperty("Carrito")]
    public virtual Cliente IdClienteNavigation { get; set; } = null!;
}
