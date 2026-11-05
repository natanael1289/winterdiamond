using VeterinariaWeb.Models.Veterinario;

namespace VeterinariaWeb.Models.Empleado
{
    public class EmpleadoConPerfilCreateDTO
    {
        public EmpleadoCreateDTO Empleado { get; set; } = new();

        public string? Especialidad { get; set; }

        public string? Matricula { get; set; }
    }
}