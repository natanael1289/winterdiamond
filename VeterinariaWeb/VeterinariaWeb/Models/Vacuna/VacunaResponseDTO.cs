
namespace VeterinariaWeb.Models.Vacuna
{
    public class VacunaResponseDTO
    {
        public int IdVacuna { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public int? DuracionMeses { get; set; }
        public decimal Precio { get; set; }
    }
}
