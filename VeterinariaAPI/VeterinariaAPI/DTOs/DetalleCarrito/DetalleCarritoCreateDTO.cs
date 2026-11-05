using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.DetalleCarrito
{
    public class DetalleCarritoCreateDTO
    {
        [Required(ErrorMessage = "El carrito es obligatorio")]
        public int IdCarrito { get; set; }

        [Required(ErrorMessage = "El producto es obligatorio")]
        public int IdProducto { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "La cantidad debe ser mayor a 0")]
        public int Cantidad { get; set; }
    }
}