namespace VeterinariaAPI.DTOs.CategoriaProducto
{
    public class CategoriaProductoResponseDTO
    {
        public int IdCategoria { get; set; }

        public string Nombre { get; set; } = null!;

        public string? Descripcion { get; set; }
    }
}