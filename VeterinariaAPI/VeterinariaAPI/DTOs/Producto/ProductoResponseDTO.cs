namespace VeterinariaAPI.DTOs.Producto
{
    public class ProductoResponseDTO
    {
        public int IdProducto { get; set; }

        public string Nombre { get; set; } = null!;

        public string? Descripcion { get; set; }

        public decimal CostoCompra { get; set; }

        public decimal PrecioVenta { get; set; }

        public int Stock { get; set; }        

        public int StockMinimo { get; set; }

        public int DiasEntregaProveedor { get; set; }

        public int IdCategoria { get; set; }

        public string NombreCategoria { get; set; } = null!;
        public string? ImageUrl { get; set; }
    }
}