namespace VeterinariaAPI.DTOs.Proveedor
{
    public class ProveedorResponseDTO
    {
        public int IdProveedor { get; set; }

        public string Nombre { get; set; } = null!;

        public string? Telefono { get; set; }

        public string? Mail { get; set; }

        public string? Direccion { get; set; }
    }
}