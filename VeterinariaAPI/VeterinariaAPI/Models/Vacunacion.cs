using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("vacunacion")]
[Index("IdMascota", Name = "FK_Vacunacion_Mascota")]
[Index("IdVacuna", Name = "FK_Vacunacion_Vacuna")]
[Index("IdVeterinario", Name = "FK_Vacunacion_Veterinario")]
public partial class Vacunacion
{
    [Key]
    public int IdVacunacion { get; set; }

    [Column(TypeName = "date")]
    public DateTime Fecha { get; set; }

    [Column(TypeName = "date")]
    public DateTime? ProximaFecha { get; set; }

    [Precision(10)]
    public decimal Precio { get; set; }

    [StringLength(500)]
    public string? Observaciones { get; set; }

    public int IdMascota { get; set; }

    public int IdVacuna { get; set; }

    public int IdVeterinario { get; set; }

    [ForeignKey("IdMascota")]
    [InverseProperty("Vacunacion")]
    public virtual Mascota IdMascotaNavigation { get; set; } = null!;

    [ForeignKey("IdVacuna")]
    [InverseProperty("Vacunacion")]
    public virtual Vacuna IdVacunaNavigation { get; set; } = null!;

    [ForeignKey("IdVeterinario")]
    [InverseProperty("Vacunacion")]
    public virtual Veterinario IdVeterinarioNavigation { get; set; } = null!;
}
