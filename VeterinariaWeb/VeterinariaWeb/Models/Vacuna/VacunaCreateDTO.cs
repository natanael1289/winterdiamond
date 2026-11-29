
using System.ComponentModel.DataAnnotations;

namespace VeterinariaWeb.Models.Vacuna
{
    public class VacunaCreateDTO
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Descripcion { get; set; }

        [Range(1, 120, ErrorMessage = "La duración debe estar entre 1 y 120 meses")]
        public int? DuracionMeses { get; set; }

        [Range(0.01, 9999999999.99, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal Precio { get; set; }
    }
}
