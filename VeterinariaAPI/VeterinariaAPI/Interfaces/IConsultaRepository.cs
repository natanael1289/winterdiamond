using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Consulta;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Interfaces;

public interface IConsultaRepository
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
