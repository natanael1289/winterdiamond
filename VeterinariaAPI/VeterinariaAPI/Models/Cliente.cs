using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("cliente")]
[Index("Documento", Name = "Documento", IsUnique = true)]
public partial class Cliente
{
    [Key]
    public int IdCliente { get; set; }

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(100)]
    public string? SegundoNombre { get; set; } = null!;

    [StringLength(100)]
    public string Apellido { get; set; } = null!;

    [StringLength(100)]
    public string? SegundoApellido { get; set; } = null!;

    [StringLength(40)]
    public string? Documento { get; set; }

    [StringLength(20)]
    public string? TipoDocumento { get; set; }

    [StringLength(30)]
    public string Telefono { get; set; } = null!;

    [StringLength(150)]
    public string? Mail { get; set; }

    [StringLength(200)]
    public string? Direccion { get; set; }
    public int Puntos { get; set; }

    [InverseProperty("IdClienteNavigation")]
    public virtual Carrito? Carrito { get; set; }

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<Favorito> Favorito { get; set; } = new List<Favorito>();

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<Mascota> Mascota { get; set; } = new List<Mascota>();

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<Resena> Resena { get; set; } = new List<Resena>();

    [InverseProperty("IdClienteNavigation")]
    public virtual Usuario? Usuario { get; set; }

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
}
