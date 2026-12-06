using System.ComponentModel.DataAnnotations;

namespace VeterinariaWeb.Models.Favorito;

public class FavoritoUpdateDTO
{
    [Range(1, int.MaxValue, ErrorMessage = "El cliente es obligatorio")]
    public int IdCliente { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "El producto es obligatorio")]
    public int IdProducto { get; set; }
}
