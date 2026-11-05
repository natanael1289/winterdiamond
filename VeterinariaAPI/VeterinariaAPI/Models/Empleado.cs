using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("empleado")]
[Index("Documento", Name = "Documento", IsUnique = true)]
public partial class Empleado
{
    [Key]
    public int IdEmpleado { get; set; }

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(100)]
    public string Apellido { get; set; } = null!;

    [StringLength(20)]
    public string? Documento { get; set; }

    [StringLength(30)]
    public string Telefono { get; set; } = null!;

    [StringLength(150)]
    public string? Mail { get; set; }

    [StringLength(50)]
    public string Cargo { get; set; } = null!;

    [InverseProperty("IdEmpleadoNavigation")]
    public virtual ICollection<Compra> Compra { get; set; } = new List<Compra>();

    [InverseProperty("IdEmpleadoNavigation")]
    public virtual ICollection<Contratacion> Contratacion { get; set; } = new List<Contratacion>();

    [InverseProperty("IdEmpleadoNavigation")]
    public virtual ICollection<Serviciomascota> Serviciomascota { get; set; } = new List<Serviciomascota>();

    [InverseProperty("IdEmpleadoNavigation")]
    public virtual Usuario? Usuario { get; set; }

    [InverseProperty("IdEmpleadoNavigation")]
    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();

    [InverseProperty("IdEmpleadoNavigation")]
    public virtual Veterinario? Veterinario { get; set; }
}
