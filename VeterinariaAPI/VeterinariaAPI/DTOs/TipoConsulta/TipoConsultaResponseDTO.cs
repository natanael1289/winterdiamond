namespace VeterinariaAPI.DTOs.TipoConsulta
{
    public class TipoConsultaResponseDTO
    {
        public int IdTipoConsulta { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
    }
}