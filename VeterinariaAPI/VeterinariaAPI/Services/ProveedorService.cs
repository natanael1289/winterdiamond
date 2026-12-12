using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Proveedor;
using VeterinariaAPI.Repositories;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Services
{
    public class ProveedorService : IProveedorService
    {
        private readonly IProveedorRepository _repository;

        public ProveedorService(IProveedorRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ProveedorResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<PaginaResultadoDTO<ProveedorResponseDTO>> BuscarAsync(
            string? nombre,
            string? telefono,
            string? mail,
            int pagina,
            int tamano)
        {
            ValidacionFiltros.Validar(pagina, tamano);

            return await _repository.BuscarAsync(
                nombre?.Trim(),
                telefono?.Trim(),
                mail?.Trim(),
                pagina,
                tamano);
        }

        public async Task<ProveedorResponseDTO?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<ProveedorResponseDTO> Create(
            ProveedorCreateDTO dto)
        {
            return await _repository.Create(dto);
        }

        public async Task<ProveedorResponseDTO?> Update(
            int id, ProveedorUpdateDTO dto)
        {
            return await _repository.Update(id, dto);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }
    }
}
