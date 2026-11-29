namespace VeterinariaAPI.DTOs.DetalleReceta
{
    public class DetalleRecetaResponseDTO
    {
        public int IdDetalleReceta { get; set; }

        public int IdReceta { get; set; }

        public int IdProducto { get; set; }

        public string NombreProducto { get; set; } = string.Empty;

        public int Cantidad { get; set; }

        public string? Dosis { get; set; }

        public string? Frecuencia { get; set; }

        public string? Duracion { get; set; }
    }
}