using System.ComponentModel.DataAnnotations;

namespace VeterinariaWeb.Models.Mascota
{
    public class MascotaClienteCreateDTO
    {
        [Required(ErrorMessage = "Ingresá el nombre de la mascota.")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Seleccioná una especie.")]
        [StringLength(50)]
        public string Especie { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Raza { get; set; }

        [StringLength(20)]
        public string? Sexo { get; set; }

        public DateTime? FechaNacimiento { get; set; }

        [Range(0.01, 999.99,
            ErrorMessage = "El peso debe ser mayor a 0.")]
        public decimal? Peso { get; set; }

        [StringLength(500)]
        public string? Observaciones { get; set; }
    }
}
