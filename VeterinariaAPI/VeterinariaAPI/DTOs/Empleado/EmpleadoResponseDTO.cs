namespace VeterinariaAPI.DTOs.Empleado
{
    public class EmpleadoResponseDTO
    {
        public int IdEmpleado { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string? Documento { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public string? Mail { get; set; }
        public string Cargo { get; set; } = string.Empty;
    }
}