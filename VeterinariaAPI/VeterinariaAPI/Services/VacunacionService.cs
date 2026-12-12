using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Vacunacion;
using VeterinariaAPI.Repositories;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Services
{
    public class VacunacionService : IVacunacionService
    {
        private readonly IVacunacionRepository _repository;

        public VacunacionService(IVacunacionRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<VacunacionResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<PaginaResultadoDTO<VacunacionResponseDTO>> BuscarAsync(
            string? nombre,
            int? idMascota,
            int? idVacuna,
            DateTime? fechaDesde,
            DateTime? fechaHasta,
            int pagina,
            int tamano)
        {
            ValidacionFiltros.Validar(pagina, tamano);

            return await _repository.BuscarAsync(
                nombre?.Trim(),
                idMascota,
                idVacuna,
                fechaDesde,
                fechaHasta,
                pagina,
                tamano);
        }

        public async Task<VacunacionResponseDTO?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<VacunacionResponseDTO?> Create(
            VacunacionCreateDTO dto)
        {
            return await _repository.Create(dto);
        }

        public async Task<VacunacionResponseDTO?> Update(
            int id, VacunacionUpdateDTO dto)
        {
            return await _repository.Update(id, dto);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }
    }
}
