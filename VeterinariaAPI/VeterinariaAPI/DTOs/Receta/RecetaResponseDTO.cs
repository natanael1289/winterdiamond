namespace VeterinariaAPI.DTOs.Receta
{
    public class RecetaResponseDTO
    {
        public int IdReceta { get; set; }

        public DateTime Fecha { get; set; }

        public string? Indicaciones { get; set; }
        public string NombreMascota { get; set; } = string.Empty;

        public int IdConsulta { get; set; }
    }
}