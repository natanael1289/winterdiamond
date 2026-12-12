using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Consulta;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Interfaces;

public interface IConsultaService
{
    Task<PaginaResultadoDTO<ConsultaResponseDTO>> BuscarAsync(
        string? nombre,
        int? idTipoConsulta,
        DateTime? fecha,
        int? idVeterinario,
        int? idMascota,
        int pagina,
        int tamano);

    Task<List<ConsultaResponseDTO>> GetAll();
    Task<ConsultaResponseDTO?> GetById(int id);
    Task<List<ConsultaResponseDTO>> GetByCliente(int idCliente);
    Task<ConsultaResponseDTO?> Create(
            ConsultaCreateDTO dto);
    Task<ConsultaResponseDTO?> Update(
            int id,
            ConsultaUpdateDTO dto);
    Task<bool> Delete(int id);
}
