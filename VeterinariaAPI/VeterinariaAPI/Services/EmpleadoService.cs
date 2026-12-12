using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Empleado;
using VeterinariaAPI.Repositories;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Services
{
    public class EmpleadoService : IEmpleadoService
    {
        private readonly IEmpleadoRepository _repository;

        public EmpleadoService(IEmpleadoRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<EmpleadoResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<PaginaResultadoDTO<EmpleadoResponseDTO>> BuscarAsync(
            string? nombre,
            string? cargo,
            int pagina,
            int tamano)
        {
            ValidacionFiltros.Validar(pagina, tamano);

            return await _repository.BuscarAsync(
                nombre?.Trim(),
                cargo?.Trim(),
                pagina,
                tamano);
        }

        public async Task<EmpleadoResponseDTO?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<EmpleadoResponseDTO> Create(EmpleadoCreateDTO dto)
        {
            return await _repository.Create(dto);
        }

        public async Task<EmpleadoResponseDTO> CreateConPerfil(
    EmpleadoConPerfilCreateDTO dto)
        {
            return await _repository.CreateConPerfil(dto);
        }

        public async Task<EmpleadoResponseDTO?> UpdateConPerfil(
    int id,
    EmpleadoConPerfilUpdateDTO dto)
        {
            return await _repository.UpdateConPerfil(id, dto);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }
    }
}
