namespace VeterinariaAPI.DTOs.Favorito
{
    public class FavoritoResponseDTO
    {
        public int IdFavorito { get; set; }

        public int IdCliente { get; set; }

        public string NombreCliente { get; set; } = null!;

        public int IdProducto { get; set; }

        public string NombreProducto { get; set; } = null!;

        public decimal PrecioVenta { get; set; }

        public string? ImageUrl { get; set; }
    }
}
