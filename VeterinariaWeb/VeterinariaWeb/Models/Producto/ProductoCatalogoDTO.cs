public class ProductoCatalogoDTO
{
    public int IdProducto { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal PrecioVenta { get; set; }

    public string NombreCategoria { get; set; } = null!;

    // Cantidad de unidades disponibles.
    public int Stock { get; set; }

    // Indica si el producto está disponible para comprar.
    public bool Disponible { get; set; }

    public string? ImageUrl { get; set; }
}