using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("tipoconsulta")]
public partial class Tipoconsulta
{
    [Key]
    public int IdTipoConsulta { get; set; }

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(300)]
    public string? Descripcion { get; set; }

    [Precision(10)]
    public decimal Precio { get; set; }

    [InverseProperty("IdTipoConsultaNavigation")]
    public virtual ICollection<Consulta> Consulta { get; set; } = new List<Consulta>();
}
