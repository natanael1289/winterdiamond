using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Vacunacion;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Interfaces;

public interface IVacunacionRepository
{
    Task<PaginaResultadoDTO<VacunacionResponseDTO>> BuscarAsync(
        string? nombre,
        int? idMascota,
        int? idVacuna,
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        int pagina,
        int tamano);

    Task<List<VacunacionResponseDTO>> GetAll();
    Task<VacunacionResponseDTO?> GetById(int id);
    Task<VacunacionResponseDTO?> Create(
            VacunacionCreateDTO dto);
    Task<VacunacionResponseDTO?> Update(
            int id,
            VacunacionUpdateDTO dto);
    Task<bool> Delete(int id);
}
