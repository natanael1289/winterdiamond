using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Vacuna;
using VeterinariaAPI.Repositories;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Services
{
    public class VacunaService : IVacunaService
    {
        private readonly IVacunaRepository _repository;

        public VacunaService(IVacunaRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<VacunaResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<PaginaResultadoDTO<VacunaResponseDTO>> BuscarAsync(
            string? nombre,
            int pagina,
            int tamano)
        {
            ValidacionFiltros.Validar(pagina, tamano);

            return await _repository.BuscarAsync(
                nombre?.Trim(),
                pagina,
                tamano);
        }

        public async Task<VacunaResponseDTO?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<VacunaResponseDTO> Create(
            VacunaCreateDTO dto)
        {
            return await _repository.Create(dto);
        }

        public async Task<VacunaResponseDTO?> Update(
            int id,
            VacunaUpdateDTO dto)
        {
            return await _repository.Update(id, dto);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }
    }
}
