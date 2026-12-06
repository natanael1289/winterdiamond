namespace VeterinariaWeb.Models.Gasto;

public class GastoResponseDTO
{
    public int IdGasto { get; set; }
    public DateTime Fecha { get; set; }
    public string Concepto { get; set; } = string.Empty;
    public decimal Importe { get; set; }
    public string TipoGasto { get; set; } = string.Empty;
}
