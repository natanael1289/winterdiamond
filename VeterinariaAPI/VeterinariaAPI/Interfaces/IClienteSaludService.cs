using VeterinariaAPI.DTOs.Turno;
using VeterinariaAPI.DTOs.Vacunacion;
using VeterinariaAPI.DTOs.Receta;
using VeterinariaAPI.DTOs.DetalleReceta;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Interfaces;

public interface IClienteSaludService
{
    Task<List<TurnoResponseDTO>> GetTurnos(int idCliente);
    Task<List<VacunacionResponseDTO>> GetVacunaciones(int idCliente);
    Task<List<RecetaResponseDTO>> GetRecetas(int idCliente);
    Task<List<DetalleRecetaResponseDTO>?> GetDetalles(int idCliente, int idReceta);
    Task<List<OpcionTurnoDTO>> GetVeterinarios();
    Task<List<OpcionTurnoDTO>> GetServicios();
    Task<(int Estado, string Mensaje, TurnoResponseDTO? Turno)> Solicitar(
        int idCliente, TurnoClienteCreateDTO dto);
    Task<(int Estado, string Mensaje, TurnoResponseDTO? Turno)> Cancelar(
        int idCliente, int idTurno);
}
