using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Resena;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Interfaces;

public interface IResenaRepository
{
    List<ResenaResponseDTO> GetAll();
    List<ResenaResponseDTO> GetByCliente(int idCliente);
    List<ResenaResponseDTO> GetPublicas(int cantidad);
    ResenaResponseDTO? GetById(int id);
    bool ReferenciasValidas(
        int idCliente, int? idServicioMascota, int? idConsulta);
    bool ReferenciaPerteneceAlCliente(
        int idCliente, int? idServicioMascota, int? idConsulta);
    bool ExisteResenaDeReferencia(
        int idCliente,
        int? idServicioMascota,
        int? idConsulta,
        int? excluirIdResena = null);
    ResenaResponseDTO Create(ResenaCreateDTO dto);
    ResenaResponseDTO? CreateForCliente(
        int idCliente, ResenaClienteCreateDTO dto);
    ResenaResponseDTO? Update(int id, ResenaUpdateDTO dto);
    ResenaResponseDTO? UpdateForCliente(
        int id, int idCliente, ResenaClienteUpdateDTO dto);
    bool Delete(int id);
    bool DeleteForCliente(int id, int idCliente);
}
