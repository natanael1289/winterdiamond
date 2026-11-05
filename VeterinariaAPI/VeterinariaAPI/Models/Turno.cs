using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("turno")]
[Index("IdMascota", Name = "FK_Turno_Mascota")]
[Index("IdVeterinario", Name = "FK_Turno_Veterinario")]
[Index("IdServicio", Name = "FK_Turno_Servicio")]
public partial class Turno
{
    [Key]
    public int IdTurno { get; set; }

    [Column(TypeName = "date")]
    public DateTime Fecha { get; set; }

    [Column(TypeName = "time")]
    public TimeSpan Hora { get; set; }

    [StringLength(30)]
    public string Estado { get; set; } = null!;

    [StringLength(20)]
    public string TipoTurno { get; set; } = "Consulta";

    [StringLength(300)]
    public string? Motivo { get; set; }

    public int IdMascota { get; set; }

    public int? IdServicio { get; set; }

    public int? IdVeterinario { get; set; }

    [InverseProperty("IdTurnoNavigation")]
    public virtual ICollection<Consulta> Consulta { get; set; } = new List<Consulta>();

    [ForeignKey("IdMascota")]
    [InverseProperty("Turno")]
    public virtual Mascota IdMascotaNavigation { get; set; } = null!;

    [ForeignKey("IdVeterinario")]
    [InverseProperty("Turno")]
    public virtual Veterinario? IdVeterinarioNavigation { get; set; }

    [ForeignKey("IdServicio")]
    public virtual Servicio? IdServicioNavigation { get; set; }
}
