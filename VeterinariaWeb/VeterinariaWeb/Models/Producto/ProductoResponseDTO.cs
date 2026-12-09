
namespace VeterinariaWeb.Models.Producto;

public class ProductoResponseDTO
{
    public int IdProducto { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public decimal CostoCompra { get; set; }

    public decimal PrecioVenta { get; set; }

    public int Stock { get; set; }    

    public int StockMinimo { get; set; }

    public int DiasEntregaProveedor { get; set; }

    public int IdCategoria { get; set; }

    public string NombreCategoria { get; set; } = string.Empty;
}
