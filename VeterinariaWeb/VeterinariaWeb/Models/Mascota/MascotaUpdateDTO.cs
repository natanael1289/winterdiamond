namespace VeterinariaWeb.Models.Mascota
{
    public class MascotaUpdateDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public string Especie { get; set; } = string.Empty;
        public string? Raza { get; set; }
        public string? Sexo { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public decimal? Peso { get; set; }
        public string? Observaciones { get; set; }
        public int IdCliente { get; set; }
    }
}
