namespace VeterinariaWeb.Models.Servicio;

public class ServicioResponseDTO
{
    public int IdServicio { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
}