using VeterinariaAPI.DTOs.Turno;
using VeterinariaAPI.DTOs.Vacunacion;
using VeterinariaAPI.DTOs.Receta;
using VeterinariaAPI.DTOs.DetalleReceta;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Services;

public class ClienteSaludService
{
    private readonly ClienteSaludRepository _repository;
    private readonly TurnoService _turnos;

    public ClienteSaludService(ClienteSaludRepository repository, TurnoService turnos)
    {
        _repository = repository;
        _turnos = turnos;
    }

    public Task<List<TurnoResponseDTO>> GetTurnos(int idCliente) => _repository.GetTurnos(idCliente);
    public Task<List<VacunacionResponseDTO>> GetVacunaciones(int idCliente) => _repository.GetVacunaciones(idCliente);
    public Task<List<RecetaResponseDTO>> GetRecetas(int idCliente) => _repository.GetRecetas(idCliente);
    public Task<List<DetalleRecetaResponseDTO>?> GetDetalles(int idCliente, int idReceta) => _repository.GetDetalles(idCliente, idReceta);
    public Task<List<OpcionTurnoDTO>> GetVeterinarios() => _repository.GetVeterinarios();
    public Task<List<OpcionTurnoDTO>> GetServicios() => _repository.GetServicios();

    public async Task<(int Estado, string Mensaje, TurnoResponseDTO? Turno)> Solicitar(
        int idCliente, TurnoClienteCreateDTO dto)
    {
        if (!await _repository.MascotaEsDelCliente(idCliente, dto.IdMascota))
            return (404, "No se encontró la mascota.", null);

        if (!dto.Fecha.HasValue || !dto.Hora.HasValue ||
            dto.Hora.Value < TimeSpan.Zero || dto.Hora.Value >= TimeSpan.FromDays(1))
            return (400, "Seleccioná una fecha y hora válidas.", null);

        var fecha = dto.Fecha.Value.Date;
        var hora = dto.Hora.Value;
        // El servidor de desarrollo utiliza la hora local de la clínica.
        if (fecha < DateTime.Today || (fecha == DateTime.Today && hora <= DateTime.Now.TimeOfDay))
            return (400, "El turno debe solicitarse para una fecha y hora futuras.", null);

        // Solo se admiten los dos tipos que valida el repositorio existente.
        if (dto.TipoTurno == "Consulta")
        {
            if (!dto.IdVeterinario.HasValue || dto.IdServicio.HasValue ||
                !await _repository.ExisteVeterinario(dto.IdVeterinario.Value))
                return (400, "Seleccioná un veterinario válido para la consulta.", null);
        }
        else if (dto.TipoTurno == "Servicio")
        {
            if (!dto.IdServicio.HasValue || dto.IdVeterinario.HasValue ||
                !await _repository.ExisteServicio(dto.IdServicio.Value))
                return (400, "Seleccioná un servicio válido.", null);
        }
        else
        {
            return (400, "El tipo de turno no es válido.", null);
        }

        // Se reutiliza la validación de horarios del TurnoRepository actual.
        // El estado y los datos de asignación se controlan del lado del servidor.
        var nuevo = await _turnos.Create(new TurnoCreateDTO
        {
            IdMascota = dto.IdMascota,
            Fecha = fecha,
            Hora = hora,
            TipoTurno = dto.TipoTurno,
            Estado = "Pendiente",
            Motivo = dto.Motivo?.Trim(),
            IdVeterinario = dto.IdVeterinario,
            IdServicio = dto.IdServicio
        });

        return nuevo is null
            ? (409, "No se pudo reservar ese horario. Elegí otro o revisá los datos.", null)
            : (201, "Solicitud registrada.", nuevo);
    }

    public async Task<(int Estado, string Mensaje, TurnoResponseDTO? Turno)> Cancelar(
        int idCliente, int idTurno)
    {
        var turno = await _repository.GetTurnoDelCliente(idCliente, idTurno);

        // Un turno ajeno y uno inexistente reciben la misma respuesta.
        if (turno is null)
            return (404, "No se encontró el turno.", null);

        if (turno.Estado == "Cancelado")
            return (400, "El turno ya está cancelado.", null);

        if (turno.Estado == "Realizado")
            return (400, "No se puede cancelar un turno ya realizado.", null);

        if (turno.Fecha.Date + turno.Hora <= DateTime.Now)
            return (400, "Solo podés cancelar turnos futuros.", null);

        if (await _repository.TieneConsulta(idTurno))
            return (409, "No se puede cancelar un turno que ya tiene una consulta asociada.", null);

        turno.Estado = "Cancelado";
        await _repository.SaveChanges();

        return (200, "Turno cancelado.", await _turnos.GetById(idTurno));
    }
}
