namespace VeterinariaAPI.DTOs.Contratacion
{
    public class ContratacionResponseDTO
    {
        public int IdContratacion { get; set; }
        public int IdEmpleado { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public decimal Sueldo { get; set; }
        public string TipoContrato { get; set; } = string.Empty;
    }
}