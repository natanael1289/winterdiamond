
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Turno;
using VeterinariaAPI.Repositories;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Services;

public class TurnoService : ITurnoService
{
    private readonly ITurnoRepository _repository;

    public TurnoService(ITurnoRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<TurnoResponseDTO>> GetAll()
    {
        return await _repository.GetAll();
    }

    public async Task<PaginaResultadoDTO<TurnoResponseDTO>> BuscarAsync(
        string? nombre,
        string? estado,
        string? tipoTurno,
        DateTime? fecha,
        int? idVeterinario,
        int? idMascota,
        int pagina,
        int tamano)
    {
        ValidacionFiltros.Validar(pagina, tamano);

        if (!string.IsNullOrWhiteSpace(estado) &&
            estado != "Pendiente" &&
            estado != "Confirmado" &&
            estado != "Realizado" &&
            estado != "Cancelado")
        {
            throw new ArgumentException(
                "El estado debe ser Pendiente, Confirmado, Realizado o Cancelado.");
        }

        if (!string.IsNullOrWhiteSpace(tipoTurno) &&
            tipoTurno != "Consulta" &&
            tipoTurno != "Servicio")
        {
            throw new ArgumentException(
                "El tipo de turno debe ser Consulta o Servicio.");
        }

        return await _repository.BuscarAsync(
            nombre?.Trim(),
            estado?.Trim(),
            tipoTurno?.Trim(),
            fecha,
            idVeterinario,
            idMascota,
            pagina,
            tamano);
    }

    public async Task<TurnoResponseDTO?> GetById(int id)
    {
        return await _repository.GetById(id);
    }

    public async Task<TurnoResponseDTO?> Create(TurnoCreateDTO dto)
    {
        return await _repository.Create(dto);
    }

    public async Task<TurnoResponseDTO?> Update(
        int id,
        TurnoUpdateDTO dto)
    {
        return await _repository.Update(id, dto);
    }

    public async Task<TurnoResponseDTO?> Confirmar(int id)
    {
        return await _repository.Confirmar(id);
    }

    public async Task<bool> Delete(int id)
    {
        return await _repository.Delete(id);
    }
}
