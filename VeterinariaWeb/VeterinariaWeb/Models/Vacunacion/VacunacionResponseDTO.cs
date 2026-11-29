
namespace VeterinariaWeb.Models.Vacunacion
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

        public string NombreMascota { get; set; } = string.Empty;
        public string EspecieMascota { get; set; } = string.Empty;
        public string NombreVacuna { get; set; } = string.Empty;
    }
}
