
using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.DetalleCarrito
{
    public class DetalleCarritoCantidadDTO
    {
        [Range(1, int.MaxValue)]
        public int Cantidad { get; set; }
    }
}
