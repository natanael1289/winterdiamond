using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.DetalleVenta
{
    public class DetalleVentaUpdateDTO
    {
        [Range(1, int.MaxValue,
            ErrorMessage = "La venta es obligatoria")]
        public int IdVenta { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "El producto es obligatorio")]
        public int IdProducto { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "La cantidad debe ser mayor a 0")]
        public int Cantidad { get; set; }

        [Range(0.01, 9999999999.99,
            ErrorMessage = "El precio de venta debe ser mayor a 0")]
        public decimal PrecioVenta { get; set; }
    }
}