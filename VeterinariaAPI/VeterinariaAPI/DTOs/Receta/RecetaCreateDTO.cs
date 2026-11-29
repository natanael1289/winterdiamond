using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Receta
{
    public class RecetaCreateDTO
    {
        [Required(ErrorMessage = "La fecha es obligatoria")]
        public DateTime Fecha { get; set; }

        [StringLength(500)]
        public string? Indicaciones { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una consulta")]
        public int IdConsulta { get; set; }
    }
}