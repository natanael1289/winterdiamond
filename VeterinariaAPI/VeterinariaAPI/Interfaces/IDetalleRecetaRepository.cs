using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.DetalleReceta;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Interfaces;

public interface IDetalleRecetaRepository
{
    List<DetalleRecetaResponseDTO> GetAll();
    DetalleRecetaResponseDTO? GetById(int id);
    bool ReferenciasValidas(int idProducto);
    DetalleRecetaResponseDTO Create(DetalleRecetaCreateDTO dto);
    DetalleRecetaResponseDTO? Update(
        int id, DetalleRecetaUpdateDTO dto);
    bool Delete(int id);
}
