using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Consulta;
using VeterinariaAPI.Repositories;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Services
{
    public class ConsultaService : IConsultaService
    {
        private readonly IConsultaRepository _repository;

        public ConsultaService(IConsultaRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ConsultaResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<PaginaResultadoDTO<ConsultaResponseDTO>> BuscarAsync(
            string? nombre,
            int? idTipoConsulta,
            DateTime? fecha,
            int? idVeterinario,
            int? idMascota,
            int pagina,
            int tamano)
        {
            ValidacionFiltros.Validar(pagina, tamano);

            return await _repository.BuscarAsync(
                nombre?.Trim(),
                idTipoConsulta,
                fecha,
                idVeterinario,
                idMascota,
                pagina,
                tamano);
        }

        public async Task<ConsultaResponseDTO?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<List<ConsultaResponseDTO>> GetByCliente(int idCliente)
        {
            return await _repository.GetByCliente(idCliente);
        }

        public async Task<ConsultaResponseDTO?> Create(
            ConsultaCreateDTO dto)
        {
            return await _repository.Create(dto);
        }

        public async Task<ConsultaResponseDTO?> Update(
            int id,
            ConsultaUpdateDTO dto)
        {
            return await _repository.Update(id, dto);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }
    }
}
