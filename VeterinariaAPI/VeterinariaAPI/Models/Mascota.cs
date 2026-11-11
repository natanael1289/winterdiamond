using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("mascota")]
[Index("IdCliente", Name = "FK_Mascota_Cliente")]
public partial class Mascota
{
    [Key]
    public int IdMascota { get; set; }

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(50)]
    public string Especie { get; set; } = null!;

    [StringLength(100)]
    public string? Raza { get; set; }

    [StringLength(20)]
    public string? Sexo { get; set; }

    [Column(TypeName = "date")]
    public DateTime? FechaNacimiento { get; set; }

    [Precision(6)]
    public decimal? Peso { get; set; }

    [StringLength(500)]
    public string? Observaciones { get; set; }

    [StringLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

    [StringLength(255)]
    public string ImageKey { get; set; } = string.Empty;

    public int IdCliente { get; set; }

    [InverseProperty("IdMascotaNavigation")]
    public virtual ICollection<Consulta> Consulta { get; set; } = new List<Consulta>();

    [ForeignKey("IdCliente")]
    [InverseProperty("Mascota")]
    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    [InverseProperty("IdMascotaNavigation")]
    public virtual ICollection<Serviciomascota> Serviciomascota { get; set; } = new List<Serviciomascota>();

    [InverseProperty("IdMascotaNavigation")]
    public virtual ICollection<Turno> Turno { get; set; } = new List<Turno>();

    [InverseProperty("IdMascotaNavigation")]
    public virtual ICollection<Vacunacion> Vacunacion { get; set; } = new List<Vacunacion>();
}
