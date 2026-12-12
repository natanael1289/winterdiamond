using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Vacuna;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Interfaces;

public interface IVacunaService
{
    Task<PaginaResultadoDTO<VacunaResponseDTO>> BuscarAsync(
        string? nombre,
        int pagina,
        int tamano);

    Task<List<VacunaResponseDTO>> GetAll();
    Task<VacunaResponseDTO?> GetById(int id);
    Task<VacunaResponseDTO> Create(
            VacunaCreateDTO dto);
    Task<VacunaResponseDTO?> Update(
            int id,
            VacunaUpdateDTO dto);
    Task<bool> Delete(int id);
}
