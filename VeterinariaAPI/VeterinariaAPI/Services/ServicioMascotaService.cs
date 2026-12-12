
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.ServicioMascota;
using VeterinariaAPI.Repositories;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Services;

public class ServicioMascotaService : IServicioMascotaService
{
    private readonly IServicioMascotaRepository _repository;

    public ServicioMascotaService(IServicioMascotaRepository repository)
    {
        _repository = repository;
    }

    public List<ServicioMascotaResponseDTO> GetAll()
    {
        return _repository.GetAll();
    }

    public async Task<PaginaResultadoDTO<ServicioMascotaResponseDTO>> BuscarAsync(
        string? nombre,
        int? idMascota,
        int? idServicio,
        int? idEmpleado,
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        int pagina,
        int tamano)
    {
        ValidacionFiltros.Validar(pagina, tamano);

        return await _repository.BuscarAsync(
            nombre?.Trim(),
            idMascota,
            idServicio,
            idEmpleado,
            fechaDesde,
            fechaHasta,
            pagina,
            tamano);
    }

    public ServicioMascotaResponseDTO? GetById(int id)
    {
        return _repository.GetById(id);
    }

    public List<ServicioMascotaResponseDTO> GetByCliente(int idCliente)
    {
        return _repository.GetByCliente(idCliente);
    }

    public bool ReferenciasValidas(
        int idMascota, int idServicio, int idEmpleado)
    {
        return _repository.ReferenciasValidas(
            idMascota, idServicio, idEmpleado);
    }

    public ServicioMascotaResponseDTO Create(ServicioMascotaCreateDTO dto)
    {
        return _repository.Create(dto);
    }

    public ServicioMascotaResponseDTO? Update(
        int id, ServicioMascotaUpdateDTO dto)
    {
        return _repository.Update(id, dto);
    }

    public bool TieneResenas(int id)
    {
        return _repository.TieneResenas(id);
    }

    public bool Delete(int id)
    {
        return _repository.Delete(id);
    }
}
