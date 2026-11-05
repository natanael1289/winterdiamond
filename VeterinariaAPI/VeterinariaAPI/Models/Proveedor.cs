using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("proveedor")]
public partial class Proveedor
{
    [Key]
    public int IdProveedor { get; set; }

    [StringLength(150)]
    public string Nombre { get; set; } = null!;

    [StringLength(30)]
    public string? Telefono { get; set; }

    [StringLength(150)]
    public string? Mail { get; set; }

    [StringLength(200)]
    public string? Direccion { get; set; }

    [InverseProperty("IdProveedorNavigation")]
    public virtual ICollection<Compra> Compra { get; set; } = new List<Compra>();
}
