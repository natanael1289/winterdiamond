using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Empleado
{
    public class EmpleadoConPerfilCreateDTO
    {
        [Required]
        public EmpleadoCreateDTO Empleado { get; set; } = new();

        public string? Especialidad { get; set; }

        public string? Matricula { get; set; }
    }
}