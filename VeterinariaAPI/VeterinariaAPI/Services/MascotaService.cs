using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Mascota;
using VeterinariaAPI.Repositories;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Services
{
    public class MascotaService : IMascotaService
    {
        private readonly IMascotaRepository _repository;

        public MascotaService(IMascotaRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<MascotaResponseDTO>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<PaginaResultadoDTO<MascotaResponseDTO>> BuscarAsync(
            string? nombre,
            string? especie,
            string? raza,
            int? idCliente,
            int pagina,
            int tamano)
        {
            ValidacionFiltros.Validar(pagina, tamano);

            return await _repository.BuscarAsync(
                nombre?.Trim(),
                especie?.Trim(),
                raza?.Trim(),
                idCliente,
                pagina,
                tamano);
        }

        public async Task<MascotaResponseDTO?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<List<MascotaResponseDTO>> GetByCliente(int idCliente)
        {
            return await _repository.GetByCliente(idCliente);
        }

        public async Task<MascotaResponseDTO> Create(MascotaCreateDTO dto)
        {
            return await _repository.Create(dto);
        }

        public async Task<MascotaResponseDTO?> Update(int id, MascotaUpdateDTO dto)
        {
            return await _repository.Update(id, dto);
        }

        public async Task<bool> UpdateImage(
    int id,
    string imageUrl,
    string imageKey)
        {
            return await _repository.UpdateImage(
                id, imageUrl, imageKey);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }

        public async Task<bool> UpdateMyPet(
    int id,
    int idCliente,
    MascotaClienteCreateDTO dto)
        {
            return await _repository.UpdateMyPet(
                id,
                idCliente,
                dto);
        }
    }
}
