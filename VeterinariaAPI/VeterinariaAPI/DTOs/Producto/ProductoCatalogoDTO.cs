namespace VeterinariaAPI.DTOs.Producto
{
    public class ProductoCatalogoDTO
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; } = null!;
        public string? Descripcion { get; set; }
        public decimal PrecioVenta { get; set; }
        public string NombreCategoria { get; set; } = null!;
        public int Stock { get; set; }
        public bool Disponible { get; set; }
        public string? ImageUrl { get; set; }
    }
}