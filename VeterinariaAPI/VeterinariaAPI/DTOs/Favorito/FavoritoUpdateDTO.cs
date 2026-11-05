using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Favorito
{
    public class FavoritoUpdateDTO
    {
        [Required(ErrorMessage = "El cliente es obligatorio")]
        public int IdCliente { get; set; }

        [Required(ErrorMessage = "El producto es obligatorio")]
        public int IdProducto { get; set; }
    }
}