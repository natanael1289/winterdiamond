using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Consulta
{
    public class ConsultaUpdateDTO
    {
        [Required(ErrorMessage = "La fecha es obligatoria")]
        public DateTime Fecha { get; set; }

        [StringLength(300)]
        public string? Motivo { get; set; }

        [StringLength(500)]
        public string? Diagnostico { get; set; }

        [StringLength(500)]
        public string? Tratamiento { get; set; }

        [StringLength(500)]
        public string? Observaciones { get; set; }

        [Range(0.01, 9999999999.99, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "La mascota es obligatoria")]
        public int IdMascota { get; set; }

        [Required(ErrorMessage = "El veterinario es obligatorio")]
        public int IdVeterinario { get; set; }

        [Required(ErrorMessage = "El tipo de consulta es obligatorio")]
        public int IdTipoConsulta { get; set; }

        public int? IdTurno { get; set; }
    }
}