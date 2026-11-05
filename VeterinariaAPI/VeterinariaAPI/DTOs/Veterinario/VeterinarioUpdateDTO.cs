using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Veterinario
{
    public class VeterinarioUpdateDTO
    {
        [StringLength(100)]
        public string? Especialidad { get; set; }

        [StringLength(50)]
        public string? Matricula { get; set; }
    }
}