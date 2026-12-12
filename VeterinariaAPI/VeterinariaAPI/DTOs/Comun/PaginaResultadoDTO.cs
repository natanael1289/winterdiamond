namespace VeterinariaAPI.DTOs.Comun;

public class PaginaResultadoDTO<T>
{
    public List<T> Items { get; set; } = new();

    public int Total { get; set; }

    public int Pagina { get; set; }

    public int Tamano { get; set; }

    public int TotalPaginas { get; set; }
}
