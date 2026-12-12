using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Gasto;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Interfaces;

public interface IGastoRepository
{
    Task<PaginaResultadoDTO<GastoResponseDTO>> BuscarAsync(
        string? concepto,
        string? tipoGasto,
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        int pagina,
        int tamano);

    List<GastoResponseDTO> GetAll();
    GastoResponseDTO? GetById(int id);
    GastoResponseDTO Create(GastoCreateDTO dto);
    GastoResponseDTO? Update(int id, GastoUpdateDTO dto);
    bool Delete(int id);
}
