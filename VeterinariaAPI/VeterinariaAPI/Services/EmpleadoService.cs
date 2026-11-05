using VeterinariaAPI.DTOs.Empleado;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Services
{
    public class EmpleadoService
    {
        private readonly EmpleadoRepository _repository;

        public EmpleadoService(EmpleadoRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<EmpleadoResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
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

        //public async Task<EmpleadoResponseDTO?> Update(int id, EmpleadoUpdateDTO dto)
        //{
        //    return await _repository.Update(id, dto);
        //}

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