using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Servicio;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Interfaces;

public interface IServicioRepository
{
    Task<PaginaResultadoDTO<ServicioResponseDTO>> BuscarAsync(
        string? nombre,
        string? descripcion,
        int pagina,
        int tamano);

    List<ServicioResponseDTO> GetAll();
    ServicioResponseDTO? GetById(int id);
    ServicioResponseDTO Create(ServicioCreateDTO dto);
    ServicioResponseDTO? Update(int id, ServicioUpdateDTO dto);
    bool EstaEnUso(int id);
    bool Delete(int id);
}
