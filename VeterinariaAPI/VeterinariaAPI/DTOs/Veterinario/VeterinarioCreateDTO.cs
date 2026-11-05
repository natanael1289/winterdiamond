using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Veterinario
{
    public class VeterinarioCreateDTO
    {
        [Required(ErrorMessage = "El empleado es obligatorio")]
        public int IdEmpleado { get; set; }

        [StringLength(100)]
        public string? Especialidad { get; set; }

        [StringLength(50)]
        public string? Matricula { get; set; }
    }
}