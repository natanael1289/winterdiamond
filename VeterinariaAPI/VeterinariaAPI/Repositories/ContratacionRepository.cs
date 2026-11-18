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
        public async Task<List<ContratacionResponseDTO>> GetByEmpleado(int idEmpleado)
        {
            return await _context.Contratacion
                .Where(c => c.IdEmpleado == idEmpleado)
                .OrderByDescending(c => c.FechaInicio)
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

        public async Task<ContratacionResponseDTO?> Create(
            ContratacionCreateDTO dto)
        {
            var empleado = await _context.Empleado
                .FindAsync(dto.IdEmpleado);

            if (empleado == null)
                return null;

            ValidarFechas(dto.FechaInicio, dto.FechaFin);

            // Comprobar si el empleado tiene una contratación sin finalizar.
            bool tieneContratacionVigente = await _context.Contratacion
                .AnyAsync(c => c.IdEmpleado == dto.IdEmpleado &&
                               c.FechaFin == null);

            if (tieneContratacionVigente)
            {
                throw new InvalidOperationException(
                    "El empleado ya tiene una contratación vigente. " +
                    "Debe finalizarla antes de registrar otra.");
            }

            // Comprobar si las fechas se superponen con otra contratación.
            DateTime fechaFinNueva = dto.FechaFin ?? DateTime.MaxValue;

            bool fechasSuperpuestas = await _context.Contratacion
                .AnyAsync(c =>
                    c.IdEmpleado == dto.IdEmpleado &&
                    c.FechaInicio <= fechaFinNueva &&
                    (c.FechaFin == null || c.FechaFin >= dto.FechaInicio));

            if (fechasSuperpuestas)
            {
                throw new InvalidOperationException(
                    "Las fechas de la contratación se superponen con otra contratación del empleado.");
            }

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

            ValidarFechas(dto.FechaInicio, dto.FechaFin);

            DateTime fechaFinNueva = dto.FechaFin ?? DateTime.MaxValue;

            bool fechasSuperpuestas = await _context.Contratacion
                .AnyAsync(c =>
                    c.IdEmpleado == contratacion.IdEmpleado &&
                    c.IdContratacion != id &&
                    c.FechaInicio <= fechaFinNueva &&
                    (c.FechaFin == null || c.FechaFin >= dto.FechaInicio));

            if (fechasSuperpuestas)
            {
                throw new InvalidOperationException(
                    "Las fechas de la contratación se superponen con otra contratación del empleado.");
            }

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

        private static void ValidarFechas(DateTime fechaInicio, DateTime? fechaFin)
        {
            if (fechaFin.HasValue && fechaFin.Value.Date < fechaInicio.Date)
            {
                throw new InvalidOperationException(
                    "La fecha de finalización no puede ser anterior a la fecha de inicio.");
            }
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