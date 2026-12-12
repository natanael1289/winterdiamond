using VeterinariaAPI.DTOs.Contratacion;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Interfaces;

public interface IContratacionService
{
    Task<List<ContratacionResponseDTO>> GetAll();
    Task<ContratacionResponseDTO?> GetById(int id);
    Task<List<ContratacionResponseDTO>> GetByEmpleado(int idEmpleado);
    Task<ContratacionResponseDTO?> Create(
            ContratacionCreateDTO dto);
    Task<ContratacionResponseDTO?> Update(
            int id,
            ContratacionUpdateDTO dto);
    Task<bool> Delete(int id);
}
