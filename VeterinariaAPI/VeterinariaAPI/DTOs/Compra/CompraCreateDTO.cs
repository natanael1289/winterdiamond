using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Compra
{
    public class CompraCreateDTO
    {
        [Required(ErrorMessage = "La fecha es obligatoria")]
        public DateTime Fecha { get; set; }

        [Range(0, 9999999999.99,
            ErrorMessage = "El total no puede ser negativo")]
        public decimal Total { get; set; }

        [Required(ErrorMessage = "El proveedor es obligatorio")]
        public int IdProveedor { get; set; }

        [Required(ErrorMessage = "El empleado es obligatorio")]
        public int IdEmpleado { get; set; }
    }
}