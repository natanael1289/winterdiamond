
namespace VeterinariaWeb.Models.Resena;

public class ResenaResponseDTO
{
    public int IdResena { get; set; }
    public int IdCliente { get; set; }
    public string NombreCliente { get; set; } = string.Empty;
    public int? IdServicioMascota { get; set; }
    public int? IdConsulta { get; set; }
    public string? NombreServicio { get; set; }
    public string? NombreConsulta { get; set; }
    public int Calificacion { get; set; }
    public string? Comentario { get; set; }
    public DateTime Fecha { get; set; }
}
