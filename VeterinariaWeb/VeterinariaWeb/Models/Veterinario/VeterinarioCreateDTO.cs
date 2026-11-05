using System.ComponentModel.DataAnnotations;

namespace VeterinariaWeb.Models.Veterinario
{
    public class VeterinarioCreateDTO
    {
        [Required]
        public int IdEmpleado { get; set; }

        [StringLength(100)]
        public string? Especialidad { get; set; }

        [StringLength(50)]
        public string? Matricula { get; set; }
    }
}