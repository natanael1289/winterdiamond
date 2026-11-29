
namespace VeterinariaWeb.Models.DetalleCompra;

public class DetalleCompraResponseDTO
{
    public int IdDetalleCompra { get; set; }
    public int IdCompra { get; set; }
    public int IdProducto { get; set; }
    public string NombreProducto { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal PrecioCompra { get; set; }
    public decimal Subtotal { get; set; }
}
