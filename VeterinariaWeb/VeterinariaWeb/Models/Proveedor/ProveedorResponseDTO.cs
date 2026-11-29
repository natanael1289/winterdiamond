
using System.ComponentModel.DataAnnotations;

namespace VeterinariaWeb.Models.Proveedor;

public class ProveedorResponseDTO
{
    public int IdProveedor { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? Telefono { get; set; }

    public string? Mail { get; set; }

    public string? Direccion { get; set; }
}
