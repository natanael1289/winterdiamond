namespace VeterinariaAPI.DTOs.Mascota
{
    public class MascotaResponseDTO
    {
        public int IdMascota { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Especie { get; set; } = string.Empty;
        public string? Raza { get; set; }
        public string? Sexo { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public decimal? Peso { get; set; }
        public string? Observaciones { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string ImageKey { get; set; } = string.Empty;
        public int IdCliente { get; set; }
        public string NombreCliente { get; set; } = string.Empty;
    }
}
