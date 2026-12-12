using VeterinariaAPI.DTOs.Resena;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Interfaces;

public interface IResenaService
{
    List<ResenaResponseDTO> GetAll();
    List<ResenaResponseDTO> GetByCliente(int idCliente);
    List<ResenaResponseDTO> GetPublicas(int cantidad);
    ResenaResponseDTO? GetById(int id);
    bool ReferenciasValidas(
        int idCliente, int? idServicioMascota, int? idConsulta);
    ResenaResponseDTO Create(ResenaCreateDTO dto);
    ResenaResponseDTO? CreateForCliente(
        int idCliente, ResenaClienteCreateDTO dto);
    ResenaResponseDTO? Update(int id, ResenaUpdateDTO dto);
    ResenaResponseDTO? UpdateForCliente(
        int id, int idCliente, ResenaClienteUpdateDTO dto);
    bool Delete(int id);
    bool DeleteForCliente(int id, int idCliente);
}
