using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Carrito
{
    public class CarritoCreateDTO
    {
        [Required(ErrorMessage = "El cliente es obligatorio")]
        public int IdCliente { get; set; }

        [Required(ErrorMessage = "La fecha de creación es obligatoria")]
        public DateTime FechaCreacion { get; set; }
    }
}