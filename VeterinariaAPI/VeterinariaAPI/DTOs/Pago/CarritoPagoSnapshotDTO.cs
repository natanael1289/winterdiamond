namespace VeterinariaAPI.DTOs.Pago
{
    public class CarritoPagoSnapshotDTO
    {
        public List<PagoItemSnapshotDTO> Items { get; set; } = new();
        public decimal Total { get; set; }
        public string? Email { get; set; }
    }
}
