using System.ComponentModel.DataAnnotations;

namespace VeterinariaWeb.Models.Compra;

public class CompraReposicionCreateDTO
{
    [Required(ErrorMessage = "La fecha es obligatoria")]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [Range(1, int.MaxValue,
        ErrorMessage = "Debés seleccionar un proveedor")]
    public int IdProveedor { get; set; }

    public List<CompraReposicionItemDTO> Items { get; set; } = new();
}

public class CompraReposicionItemDTO
{
    public int IdProducto { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "La cantidad debe ser mayor a 0")]
    public int Cantidad { get; set; }

    [Range(0.01, 9999999999.99,
        ErrorMessage = "El precio de compra debe ser mayor a 0")]
    public decimal PrecioCompra { get; set; }
}
