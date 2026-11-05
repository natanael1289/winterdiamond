namespace VeterinariaWeb.Models.Empleado
{
    public class EmpleadoConPerfilUpdateDTO
    {
        public EmpleadoUpdateDTO Empleado { get; set; } = new();

        public string? Especialidad { get; set; }

        public string? Matricula { get; set; }
    }
}