
using VeterinariaAPI.DTOs.DetalleCarrito;

namespace VeterinariaWeb.Models.Carrito
{
    public class CarritoResponseDTO
    {
        public int IdCarrito { get; set; }
        public int IdCliente { get; set; }
        public string NombreCliente { get; set; } = null!;
        public DateTime FechaCreacion { get; set; }
        public List<DetalleCarritoResponseDTO> Detalles { get; set; } = new();
        public decimal Total { get; set; }
    }
}
