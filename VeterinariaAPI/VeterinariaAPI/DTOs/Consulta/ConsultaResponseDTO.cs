namespace VeterinariaAPI.DTOs.Consulta
{
    public class ConsultaResponseDTO
    {
        public int IdConsulta { get; set; }
        public DateTime Fecha { get; set; }
        public string? Motivo { get; set; }
        public string? Diagnostico { get; set; }
        public string? Tratamiento { get; set; }
        public string? Observaciones { get; set; }
        public decimal Precio { get; set; }
        public int IdMascota { get; set; }
        public int IdVeterinario { get; set; }
        public int IdTipoConsulta { get; set; }
        public int? IdTurno { get; set; }
    }
}