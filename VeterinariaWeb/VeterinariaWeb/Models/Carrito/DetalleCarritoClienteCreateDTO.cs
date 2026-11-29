
using System.ComponentModel.DataAnnotations;

namespace VeterinariaWeb.Models.Carrito
{
    public class DetalleCarritoClienteCreateDTO
    {
        [Required]
        public int IdProducto { get; set; }

        [Range(1, int.MaxValue)]
        public int Cantidad { get; set; }
    }
}
