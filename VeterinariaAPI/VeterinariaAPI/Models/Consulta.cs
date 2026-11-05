using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("consulta")]
[Index("IdMascota", Name = "FK_Consulta_Mascota")]
[Index("IdTipoConsulta", Name = "FK_Consulta_TipoConsulta")]
[Index("IdTurno", Name = "FK_Consulta_Turno")]
[Index("IdVeterinario", Name = "FK_Consulta_Veterinario")]
public partial class Consulta
{
    [Key]
    public int IdConsulta { get; set; }

    [Column(TypeName = "date")]
    public DateTime Fecha { get; set; }

    [StringLength(300)]
    public string? Motivo { get; set; }

    [StringLength(500)]
    public string? Diagnostico { get; set; }

    [StringLength(500)]
    public string? Tratamiento { get; set; }

    [StringLength(500)]
    public string? Observaciones { get; set; }

    [Precision(10)]
    public decimal Precio { get; set; }

    public int IdMascota { get; set; }

    public int IdVeterinario { get; set; }

    public int IdTipoConsulta { get; set; }

    public int? IdTurno { get; set; }

    [ForeignKey("IdMascota")]
    [InverseProperty("Consulta")]
    public virtual Mascota IdMascotaNavigation { get; set; } = null!;

    [ForeignKey("IdTipoConsulta")]
    [InverseProperty("Consulta")]
    public virtual Tipoconsulta IdTipoConsultaNavigation { get; set; } = null!;

    [ForeignKey("IdTurno")]
    [InverseProperty("Consulta")]
    public virtual Turno? IdTurnoNavigation { get; set; }

    [ForeignKey("IdVeterinario")]
    [InverseProperty("Consulta")]
    public virtual Veterinario IdVeterinarioNavigation { get; set; } = null!;

    [InverseProperty("IdConsultaNavigation")]
    public virtual Receta? Receta { get; set; }

    [InverseProperty("IdConsultaNavigation")]
    public virtual ICollection<Resena> Resena { get; set; } = new List<Resena>();
}
