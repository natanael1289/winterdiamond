using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Venta
{
    public class VentaCreateDTO
    {
        [Required(ErrorMessage = "La fecha es obligatoria")]
        public DateTime Fecha { get; set; }

        [Range(0, 9999999999.99,
            ErrorMessage = "El total no puede ser negativo")]
        public decimal Total { get; set; }

        public int? IdCliente { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "El empleado es obligatorio")]
        public int IdEmpleado { get; set; }
    }
}