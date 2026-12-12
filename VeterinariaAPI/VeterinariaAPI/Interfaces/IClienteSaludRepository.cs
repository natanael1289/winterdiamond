using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Turno;
using VeterinariaAPI.DTOs.Vacunacion;
using VeterinariaAPI.DTOs.Receta;
using VeterinariaAPI.DTOs.DetalleReceta;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Interfaces;

public interface IClienteSaludRepository
{
    Task<List<TurnoResponseDTO>> GetTurnos(int idCliente);
    Task<Turno?> GetTurnoDelCliente(int idCliente, int idTurno);
    Task<bool> TieneConsulta(int idTurno);
    Task SaveChanges();
    Task<List<VacunacionResponseDTO>> GetVacunaciones(int idCliente);
    Task<List<RecetaResponseDTO>> GetRecetas(int idCliente);
    Task<List<DetalleRecetaResponseDTO>?> GetDetalles(int idCliente, int idReceta);
    Task<bool> MascotaEsDelCliente(int idCliente, int idMascota);
    Task<bool> ExisteVeterinario(int id);
    Task<bool> ExisteServicio(int id);
    Task<List<OpcionTurnoDTO>> GetVeterinarios();
    Task<List<OpcionTurnoDTO>> GetServicios();
}
