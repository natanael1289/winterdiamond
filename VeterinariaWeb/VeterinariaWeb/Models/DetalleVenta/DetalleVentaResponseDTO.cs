
namespace VeterinariaWeb.Models.DetalleVenta;

public class DetalleVentaResponseDTO
{
    public int IdDetalleVenta { get; set; }
    public int IdVenta { get; set; }
    public int IdProducto { get; set; }
    public string NombreProducto { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal PrecioVenta { get; set; }
    public decimal Subtotal { get; set; }
}
