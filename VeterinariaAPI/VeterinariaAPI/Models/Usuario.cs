using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("usuario")]
[Index("IdCliente", Name = "IdCliente", IsUnique = true)]
[Index("IdEmpleado", Name = "IdEmpleado", IsUnique = true)]
[Index("NombreUsuario", Name = "NombreUsuario", IsUnique = true)]
public partial class Usuario
{
    [Key]
    public int IdUsuario { get; set; }

    [StringLength(100)]
    public string NombreUsuario { get; set; } = null!;


    [StringLength(255)]
    public string PasswordHash { get; set; } = string.Empty;

    [StringLength(30)]
    public string Rol { get; set; } = null!;

    public int? IdCliente { get; set; }

    public int? IdEmpleado { get; set; }

    [Required]
    public bool Activo { get; set; }

    [ForeignKey("IdCliente")]
    [InverseProperty("Usuario")]
    public virtual Cliente? IdClienteNavigation { get; set; }

    [ForeignKey("IdEmpleado")]
    [InverseProperty("Usuario")]
    public virtual Empleado? IdEmpleadoNavigation { get; set; }
}
