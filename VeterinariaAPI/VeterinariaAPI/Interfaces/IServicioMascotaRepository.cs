using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.ServicioMascota;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Interfaces;

public interface IServicioMascotaRepository
{
    Task<PaginaResultadoDTO<ServicioMascotaResponseDTO>> BuscarAsync(
        string? nombre,
        int? idMascota,
        int? idServicio,
        int? idEmpleado,
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        int pagina,
        int tamano);

    List<ServicioMascotaResponseDTO> GetAll();
    ServicioMascotaResponseDTO? GetById(int id);
    List<ServicioMascotaResponseDTO> GetByCliente(int idCliente);
    bool ReferenciasValidas(
        int idMascota, int idServicio, int idEmpleado);
    ServicioMascotaResponseDTO Create(ServicioMascotaCreateDTO dto);
    ServicioMascotaResponseDTO? Update(
        int id, ServicioMascotaUpdateDTO dto);
    bool TieneResenas(int id);
    bool Delete(int id);
}
