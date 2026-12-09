namespace VeterinariaAPI.DTOs.Producto
{
    public class ProductoInventarioDTO
    {
        public int IdProducto { get; set; }

        public string Nombre { get; set; } = null!;

        public string NombreCategoria { get; set; } = null!;

        public decimal CostoCompra { get; set; }

        public decimal PrecioVenta { get; set; }

        public int Stock { get; set; }

        public int StockMinimo { get; set; }

        public int DiasEntregaProveedor { get; set; }

        public int Vendidos30Dias { get; set; }

        public decimal PromedioDiario { get; set; }

        public int? DiasCobertura { get; set; }

        public int StockSeguridad { get; set; }

        public int PuntoPedido { get; set; }

        public int CantidadRecomendada { get; set; }

        public string Estado { get; set; } = null!;

        public string EstadoEtiqueta { get; set; } = null!;

        public int? ProveedorSugeridoId { get; set; }

        public string? ProveedorSugeridoNombre { get; set; }
    }
}
