using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Favorito
{
    public class FavoritoClienteCreateDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "El producto es obligatorio")]
        public int IdProducto { get; set; }
    }
}
