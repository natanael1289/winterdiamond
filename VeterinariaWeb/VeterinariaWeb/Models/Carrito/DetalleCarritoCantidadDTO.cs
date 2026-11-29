
using System.ComponentModel.DataAnnotations;

namespace VeterinariaWeb.Models.Carrito
{
    public class DetalleCarritoCantidadDTO
    {
        [Range(1, int.MaxValue)]
        public int Cantidad { get; set; }
    }
}
