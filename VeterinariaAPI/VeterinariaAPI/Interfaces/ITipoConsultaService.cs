using VeterinariaAPI.DTOs.TipoConsulta;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Interfaces;

public interface ITipoConsultaService
{
    Task<List<TipoConsultaResponseDTO>> GetAll();
    Task<TipoConsultaResponseDTO?> GetById(int id);
    Task<TipoConsultaResponseDTO> Create(
            TipoConsultaCreateDTO dto);
    Task<TipoConsultaResponseDTO?> Update(
            int id,
            TipoConsultaUpdateDTO dto);
    Task<bool> Delete(int id);
}
