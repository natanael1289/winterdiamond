using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.DetalleReceta
{
    public class DetalleRecetaCreateDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una receta")]
        public int IdReceta { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un producto")]
        public int IdProducto { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public int Cantidad { get; set; }

        [StringLength(100)]
        public string? Dosis { get; set; }

        [StringLength(100)]
        public string? Frecuencia { get; set; }

        [StringLength(100)]
        public string? Duracion { get; set; }
    }
}