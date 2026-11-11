namespace VeterinariaAPI.DTOs.Veterinario
{
    public class VeterinarioResponseDTO
    {
        public int IdEmpleado { get; set; }
        public string? NombreEmpleado { get; set; }
        public string? ApellidoEmpleado { get; set; }
        public string? Especialidad { get; set; }
        public string? Matricula { get; set; }
    }
}