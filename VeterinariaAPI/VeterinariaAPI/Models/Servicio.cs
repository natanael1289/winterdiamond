using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("servicio")]
public partial class Servicio
{
    [Key]
    public int IdServicio { get; set; }

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(300)]
    public string? Descripcion { get; set; }

    [Precision(10)]
    public decimal Precio { get; set; }

    [InverseProperty("IdServicioNavigation")]
    public virtual ICollection<Serviciomascota> Serviciomascota { get; set; } = new List<Serviciomascota>();
}
