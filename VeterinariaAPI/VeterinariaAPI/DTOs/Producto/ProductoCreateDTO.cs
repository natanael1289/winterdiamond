using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Producto
{
    public class ProductoCreateDTO
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(150)]
        public string Nombre { get; set; } = null!;

        [StringLength(500)]
        public string? Descripcion { get; set; }

        [Range(0.01, 9999999999.99,
            ErrorMessage = "El costo de compra debe ser mayor a 0")]
        public decimal CostoCompra { get; set; }

        [Range(0.01, 9999999999.99,
            ErrorMessage = "El precio de venta debe ser mayor a 0")]
        public decimal PrecioVenta { get; set; }

        [Range(0, int.MaxValue)]
        public int Stock { get; set; }        

        [Range(0, 9999,
            ErrorMessage = "El stock mínimo no puede ser negativo")]
        public int StockMinimo { get; set; } = 5;

        [Range(0, 90,
            ErrorMessage = "Los días de entrega deben estar entre 0 y 90")]
        public int DiasEntregaProveedor { get; set; } = 3;

        [Required(ErrorMessage = "La categoría es obligatoria")]
        public int IdCategoria { get; set; }
    }
}