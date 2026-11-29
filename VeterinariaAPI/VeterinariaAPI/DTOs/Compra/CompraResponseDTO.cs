namespace VeterinariaAPI.DTOs.Compra
{
    public class CompraResponseDTO
    {
        public int IdCompra { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public int IdProveedor { get; set; }
        public string NombreProveedor { get; set; } = null!;        
    }
}