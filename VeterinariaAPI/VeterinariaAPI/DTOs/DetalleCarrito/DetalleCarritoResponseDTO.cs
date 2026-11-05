namespace VeterinariaAPI.DTOs.DetalleCarrito
{
    public class DetalleCarritoResponseDTO
    {
        public int IdDetalleCarrito { get; set; }

        public int IdCarrito { get; set; }

        public int IdProducto { get; set; }

        public string NombreProducto { get; set; } = null!;

        public int Cantidad { get; set; }
    }
}