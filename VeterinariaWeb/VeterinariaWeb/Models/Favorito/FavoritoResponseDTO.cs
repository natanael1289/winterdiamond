namespace VeterinariaWeb.Models.Favorito;

public class FavoritoResponseDTO
{
    public int IdFavorito { get; set; }
    public int IdCliente { get; set; }
    public string NombreCliente { get; set; } = string.Empty;
    public int IdProducto { get; set; }
    public string NombreProducto { get; set; } = string.Empty;
    public decimal PrecioVenta { get; set; }
    public string? ImageUrl { get; set; }
}
