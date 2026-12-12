using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Turno;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Interfaces;

public interface ITurnoRepository
{
    Task<PaginaResultadoDTO<TurnoResponseDTO>> BuscarAsync(
        string? nombre,
        string? estado,
        string? tipoTurno,
        DateTime? fecha,
        int? idVeterinario,
        int? idMascota,
        int pagina,
        int tamano);

    Task<List<TurnoResponseDTO>> GetAll();
    Task<TurnoResponseDTO?> GetById(int id);
    Task<TurnoResponseDTO?> Create(TurnoCreateDTO dto);
    Task<TurnoResponseDTO?> Update(
            int id,
            TurnoUpdateDTO dto);
    Task<TurnoResponseDTO?> Confirmar(int id);
    Task<bool> Delete(int id);
}
