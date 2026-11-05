using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("receta")]
[Index("IdConsulta", Name = "IdConsulta", IsUnique = true)]
public partial class Receta
{
    [Key]
    public int IdReceta { get; set; }

    [Column(TypeName = "date")]
    public DateTime Fecha { get; set; }

    [StringLength(500)]
    public string? Indicaciones { get; set; }

    public int IdConsulta { get; set; }

    [InverseProperty("IdRecetaNavigation")]
    public virtual ICollection<Detallereceta> Detallereceta { get; set; } = new List<Detallereceta>();

    [ForeignKey("IdConsulta")]
    [InverseProperty("Receta")]
    public virtual Consulta IdConsultaNavigation { get; set; } = null!;
}
