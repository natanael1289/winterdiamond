namespace VeterinariaAPI.DTOs.Vacunacion
{
    public class VacunacionResponseDTO
    {
        public int IdVacunacion { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime? ProximaFecha { get; set; }
        public decimal Precio { get; set; }
        public string? Observaciones { get; set; }
        public int IdMascota { get; set; }
        public int IdVacuna { get; set; }
        public int IdVeterinario { get; set; }
    }
}