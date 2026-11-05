using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Vacunacion
{
    public class VacunacionCreateDTO
    {
        [Required(ErrorMessage = "La fecha es obligatoria")]
        public DateTime Fecha { get; set; }

        public DateTime? ProximaFecha { get; set; }

        [Range(0.01, 9999999999.99, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal Precio { get; set; }

        [StringLength(500)]
        public string? Observaciones { get; set; }

        [Required(ErrorMessage = "La mascota es obligatoria")]
        public int IdMascota { get; set; }

        [Required(ErrorMessage = "La vacuna es obligatoria")]
        public int IdVacuna { get; set; }

        [Required(ErrorMessage = "El veterinario es obligatorio")]
        public int IdVeterinario { get; set; }
    }
}