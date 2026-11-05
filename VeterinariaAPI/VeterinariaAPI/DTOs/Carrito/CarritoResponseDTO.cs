namespace VeterinariaAPI.DTOs.Carrito
{
    public class CarritoResponseDTO
    {
        public int IdCarrito { get; set; }

        public int IdCliente { get; set; }

        public string NombreCliente { get; set; } = null!;

        public DateTime FechaCreacion { get; set; }
    }
}