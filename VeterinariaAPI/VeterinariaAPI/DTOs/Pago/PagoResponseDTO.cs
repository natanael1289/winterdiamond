namespace VeterinariaAPI.DTOs.Pago
{
    public class PagoResponseDTO
    {
        public int IdPago { get; set; }
        public int IdCliente { get; set; }
        public int? IdVenta { get; set; }
        public string Origen { get; set; } = null!;
        public string? MercadoPagoOrderId { get; set; }
        public decimal Monto { get; set; }
        public string Moneda { get; set; } = null!;
        public string Estado { get; set; } = null!;
        public string? EstadoMercadoPago { get; set; }
        public string? EstadoDetalle { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaActualizacion { get; set; }
    }
}
