namespace VeterinariaAPI.DTOs.Cliente
{
    public class ClienteResponseDTO
    {
        public int IdCliente { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string SegundoNombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string SegundoApellido { get; set; } = string.Empty;
        public string? Documento { get; set; }
        public string? TipoDocumento { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public string? Mail { get; set; }
        public string? Direccion { get; set; }
        public int Puntos { get; set; }
    }
}
