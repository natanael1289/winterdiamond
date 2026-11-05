using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.DetalleCompra
{
    public class DetalleCompraCreateDTO
    {
        [Range(1, int.MaxValue,
            ErrorMessage = "La compra es obligatoria")]
        public int IdCompra { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "El producto es obligatorio")]
        public int IdProducto { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "La cantidad debe ser mayor a 0")]
        public int Cantidad { get; set; }

        [Range(0.01, 9999999999.99,
            ErrorMessage = "El precio de compra debe ser mayor a 0")]
        public decimal PrecioCompra { get; set; }
    }
}