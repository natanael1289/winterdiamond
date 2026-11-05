using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.DTOs.Usuario
{
    public class VincularClienteDTO
    {
        [Required]
        public int IdCliente { get; set; }
    }
}