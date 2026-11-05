using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("resena")]
[Index("IdCliente", Name = "FK_Resena_Cliente")]
[Index("IdConsulta", Name = "FK_Resena_Consulta")]
[Index("IdServicioMascota", Name = "FK_Resena_Servicio")]
public partial class Resena
{
    [Key]
    public int IdResena { get; set; }

    public int IdCliente { get; set; }

    public int? IdServicioMascota { get; set; }

    public int? IdConsulta { get; set; }

    public int Calificacion { get; set; }

    [StringLength(1000)]
    public string? Comentario { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Fecha { get; set; }

    [ForeignKey("IdCliente")]
    [InverseProperty("Resena")]
    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    [ForeignKey("IdConsulta")]
    [InverseProperty("Resena")]
    public virtual Consulta? IdConsultaNavigation { get; set; }

    [ForeignKey("IdServicioMascota")]
    [InverseProperty("Resena")]
    public virtual Serviciomascota? IdServicioMascotaNavigation { get; set; }
}
