using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("gasto")]
public partial class Gasto
{
    [Key]
    public int IdGasto { get; set; }

    [Column(TypeName = "date")]
    public DateTime Fecha { get; set; }

    [StringLength(200)]
    public string Concepto { get; set; } = null!;

    [Precision(10)]
    public decimal Importe { get; set; }

    [StringLength(100)]
    public string TipoGasto { get; set; } = null!;
}
