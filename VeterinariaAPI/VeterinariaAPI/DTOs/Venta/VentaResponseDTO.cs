namespace VeterinariaAPI.DTOs.Venta
{
    public class VentaResponseDTO
    {
        public int IdVenta { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public int? IdCliente { get; set; }
        public string? NombreCliente { get; set; }
        public int IdEmpleado { get; set; }
        public string NombreEmpleado { get; set; } = null!;
    }
}