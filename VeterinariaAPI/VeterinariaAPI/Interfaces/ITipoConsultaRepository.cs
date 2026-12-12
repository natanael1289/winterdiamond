using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.TipoConsulta;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Interfaces;

public interface ITipoConsultaRepository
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
