using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("vacuna")]
public partial class Vacuna
{
    [Key]
    public int IdVacuna { get; set; }

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(300)]
    public string? Descripcion { get; set; }

    public int? DuracionMeses { get; set; }

    [Precision(10)]
    public decimal Precio { get; set; }

    [InverseProperty("IdVacunaNavigation")]
    public virtual ICollection<Vacunacion> Vacunacion { get; set; } = new List<Vacunacion>();
}
