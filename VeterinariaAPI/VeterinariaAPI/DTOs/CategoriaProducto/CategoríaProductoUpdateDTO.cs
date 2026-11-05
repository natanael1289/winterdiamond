using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.CategoriaProducto
{
    public class CategoriaProductoUpdateDTO
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres")]
        public string Nombre { get; set; } = null!;

        [StringLength(300, ErrorMessage = "La descripción no puede superar los 300 caracteres")]
        public string? Descripcion { get; set; }
    }
}