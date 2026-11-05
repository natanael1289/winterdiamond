using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Contratacion
{
    public class ContratacionCreateDTO
    {
        [Required(ErrorMessage = "El empleado es obligatorio")]
        public int IdEmpleado { get; set; }

        [Required(ErrorMessage = "La fecha de inicio es obligatoria")]
        public DateTime FechaInicio { get; set; }

        public DateTime? FechaFin { get; set; }

        [Range(0.01, 9999999999.99, ErrorMessage = "El sueldo debe ser mayor a 0")]
        public decimal Sueldo { get; set; }

        [Required(ErrorMessage = "El tipo de contrato es obligatorio")]
        [StringLength(50)]
        public string TipoContrato { get; set; } = string.Empty;
    }
}