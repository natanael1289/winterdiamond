using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaAPI.Models;

[Table("pago")]
[Index("MercadoPagoOrderId", Name = "UQ_Pago_MercadoPagoOrderId", IsUnique = true)]
[Index("IdCliente", Name = "FK_Pago_Cliente")]
[Index("IdVenta", Name = "FK_Pago_Venta")]
public partial class Pago
{
    [Key]
    public int IdPago { get; set; }

    public int IdCliente { get; set; }

    public int? IdVenta { get; set; }

    [StringLength(20)]
    public string Origen { get; set; } = "CARRITO";

    [StringLength(100)]
    public string? MercadoPagoOrderId { get; set; }

    [StringLength(150)]
    public string Referencia { get; set; } = null!;

    [StringLength(100)]
    public string IdempotencyKey { get; set; } = null!;

    [Precision(10, 2)]
    public decimal Monto { get; set; }

    [StringLength(3)]
    public string Moneda { get; set; } = "UYU";

    [StringLength(30)]
    public string Estado { get; set; } = "PENDIENTE";

    [StringLength(50)]
    public string? EstadoMercadoPago { get; set; }

    [StringLength(250)]
    public string? EstadoDetalle { get; set; }

    [Column(TypeName = "longtext")]
    public string? ItemsJson { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    [Column(TypeName = "datetime")]
    public DateTime? FechaActualizacion { get; set; }
}
