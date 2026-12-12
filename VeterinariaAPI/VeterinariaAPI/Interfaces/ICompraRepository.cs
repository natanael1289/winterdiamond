using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Compra;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Interfaces;

public interface ICompraRepository
{
    Task<PaginaResultadoDTO<CompraResponseDTO>> BuscarAsync(
        string? proveedor,
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        int pagina,
        int tamano);

    Task<List<CompraResponseDTO>> GetAll();
    Task<CompraResponseDTO?> GetById(int id);
    Task<CompraResponseDTO?> Create(
            CompraCreateDTO dto);
    Task<CompraResponseDTO?> CreateReposicion(
            CompraReposicionCreateDTO dto);
    Task<CompraResponseDTO?> Update(int id, CompraUpdateDTO dto);
    Task<bool> Delete(int id);
}
