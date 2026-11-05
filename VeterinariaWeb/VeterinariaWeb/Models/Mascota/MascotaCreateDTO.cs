using System.ComponentModel.DataAnnotations;

namespace VeterinariaWeb.Models.Mascota
{
    public class MascotaCreateDTO
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debés seleccionar una especie.")]
        public string Especie { get; set; } = string.Empty;

        public string? Raza { get; set; }
        public string? Sexo { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public decimal? Peso { get; set; }
        public string? Observaciones { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debés seleccionar un cliente.")]
        public int IdCliente { get; set; }
    }
}