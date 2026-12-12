using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Venta;
using VeterinariaAPI.Models;
using System.Data;

namespace VeterinariaAPI.Interfaces;

public interface IVentaRepository
{
    Task<PaginaResultadoDTO<VentaResponseDTO>> BuscarAsync(
        string? cliente,
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        int pagina,
        int tamano);

    Task<List<VentaResponseDTO>> GetAll();
    Task<VentaResponseDTO?> GetById(int id);
    Task<VentaResponseDTO?> Create(VentaCreateDTO dto);
    Task<bool> Delete(int id);
    Task<VentaResponseDTO> Comprar(int idCliente);
}
