using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Contratacion;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Repositories
{
    public class ContratacionRepository
    {
        private readonly VeterinariaContext _context;

        public ContratacionRepository(VeterinariaContext context)
        {
            _context = context;
        }

        public async Task<List<ContratacionResponseDTO>> GetAll()
        {
            return await _context.Contratacion
                .Select(c => new ContratacionResponseDTO
                {
                    IdContratacion = c.IdContratacion,
                    IdEmpleado = c.IdEmpleado,
                    FechaInicio = c.FechaInicio,
                    FechaFin = c.FechaFin,
                    Sueldo = c.Sueldo,
                    TipoContrato = c.TipoContrato
                })
                .ToListAsync();
        }

        public async Task<ContratacionResponseDTO?> GetById(int id)
        {
            return await _context.Contratacion
                .Where(c => c.IdContratacion == id)
                .Select(c => new ContratacionResponseDTO
                {
                    IdContratacion = c.IdContratacion,
                    IdEmpleado = c.IdEmpleado,
                    FechaInicio = c.FechaInicio,
                    FechaFin = c.FechaFin,
                    Sueldo = c.Sueldo,
                    TipoContrato = c.TipoContrato
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ContratacionResponseDTO?> Create(
            ContratacionCreateDTO dto)
        {
            var empleado = await _context.Empleado
                .FindAsync(dto.IdEmpleado);

            if (empleado == null)
                return null;

            var contratacion = new Contratacion
            {
                IdEmpleado = dto.IdEmpleado,
                FechaInicio = dto.FechaInicio,
                FechaFin = dto.FechaFin,
                Sueldo = dto.Sueldo,
                TipoContrato = dto.TipoContrato
            };

            _context.Contratacion.Add(contratacion);

            await _context.SaveChangesAsync();

            return new ContratacionResponseDTO
            {
                IdContratacion = contratacion.IdContratacion,
                IdEmpleado = contratacion.IdEmpleado,
                FechaInicio = contratacion.FechaInicio,
                FechaFin = contratacion.FechaFin,
                Sueldo = contratacion.Sueldo,
                TipoContrato = contratacion.TipoContrato
            };
        }

        public async Task<ContratacionResponseDTO?> Update(
            int id,
            ContratacionUpdateDTO dto)
        {
            var contratacion = await _context.Contratacion
                .FindAsync(id);

            if (contratacion == null)
                return null;

            contratacion.FechaInicio = dto.FechaInicio;
            contratacion.FechaFin = dto.FechaFin;
            contratacion.Sueldo = dto.Sueldo;
            contratacion.TipoContrato = dto.TipoContrato;

            await _context.SaveChangesAsync();

            return new ContratacionResponseDTO
            {
                IdContratacion = contratacion.IdContratacion,
                IdEmpleado = contratacion.IdEmpleado,
                FechaInicio = contratacion.FechaInicio,
                FechaFin = contratacion.FechaFin,
                Sueldo = contratacion.Sueldo,
                TipoContrato = contratacion.TipoContrato
            };
        }

        public async Task<bool> Delete(int id)
        {
            var contratacion = await _context.Contratacion
                .FindAsync(id);

            if (contratacion == null)
                return false;

            _context.Contratacion.Remove(contratacion);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}