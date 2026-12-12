using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Receta;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Interfaces;

public interface IRecetaRepository
{
    Task<PaginaResultadoDTO<RecetaResponseDTO>> BuscarAsync(
        string? nombre,
        int? idConsulta,
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        int pagina,
        int tamano);

    List<RecetaResponseDTO> GetAll();
    RecetaResponseDTO? GetById(int id);
    bool ConsultaDisponible(int idConsulta, int? idRecetaExcluir = null);
    RecetaResponseDTO Create(RecetaCreateDTO dto);
    RecetaResponseDTO? Update(int id, RecetaUpdateDTO dto);
    bool TieneDetalles(int id);
    bool Delete(int id);
}
