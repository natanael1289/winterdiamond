using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Cliente;
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.Models;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly VeterinariaContext _context;

        public ClienteRepository(VeterinariaContext context)
        {
            _context = context;
        }

        public async Task<List<ClienteResponseDTO>> GetAll()
        {
            return await _context.Cliente
                .Select(c => new ClienteResponseDTO
                {
                    IdCliente = c.IdCliente,
                    Nombre = c.Nombre,
                    SegundoNombre = c.SegundoNombre ?? string.Empty,
                    Apellido = c.Apellido,
                    SegundoApellido = c.SegundoApellido ?? string.Empty,
                    Documento = c.Documento,
                    Telefono = c.Telefono,
                    Mail = c.Mail,
                    Direccion = c.Direccion,
                    Puntos = c.Puntos
                })
                .ToListAsync();
        }

        public async Task<PaginaResultadoDTO<ClienteResponseDTO>> BuscarAsync(
            string? nombre,
            string? documento,
            string? telefono,
            string? mail,
            int pagina,
            int tamano)
        {
            IQueryable<Cliente> query = _context.Cliente.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(nombre))
            {
                var texto = nombre.Trim();

                query = query.Where(c =>
                    c.Nombre.Contains(texto) ||
                    c.Apellido.Contains(texto) ||
                    (c.SegundoNombre != null && c.SegundoNombre.Contains(texto)) ||
                    (c.SegundoApellido != null && c.SegundoApellido.Contains(texto)));
            }

            if (!string.IsNullOrWhiteSpace(documento))
            {
                var texto = documento.Trim();

                query = query.Where(c =>
                    c.Documento != null && c.Documento.Contains(texto));
            }

            if (!string.IsNullOrWhiteSpace(telefono))
            {
                var texto = telefono.Trim();

                query = query.Where(c => c.Telefono.Contains(texto));
            }

            if (!string.IsNullOrWhiteSpace(mail))
            {
                var texto = mail.Trim();

                query = query.Where(c =>
                    c.Mail != null && c.Mail.Contains(texto));
            }

            return await Paginacion.PaginarAsync(
                query
                    .OrderBy(c => c.Apellido)
                    .ThenBy(c => c.Nombre)
                    .ThenBy(c => c.IdCliente)
                    .Select(c => new ClienteResponseDTO
                    {
                        IdCliente = c.IdCliente,
                        Nombre = c.Nombre,
                        SegundoNombre = c.SegundoNombre ?? string.Empty,
                        Apellido = c.Apellido,
                        SegundoApellido = c.SegundoApellido ?? string.Empty,
                        Documento = c.Documento,
                        Telefono = c.Telefono,
                        Mail = c.Mail,
                        Direccion = c.Direccion,
                        Puntos = c.Puntos
                    }),
                pagina,
                tamano);
        }

        public async Task<ClienteResponseDTO?> GetById(int id)
        {
            return await _context.Cliente
                .Where(c => c.IdCliente == id)
                .Select(c => new ClienteResponseDTO
                {
                    IdCliente = c.IdCliente,
                    Nombre = c.Nombre,
                    SegundoNombre = c.SegundoNombre ?? string.Empty,
                    Apellido = c.Apellido,
                    SegundoApellido = c.SegundoApellido ?? string.Empty,
                    Documento = c.Documento,
                    Telefono = c.Telefono,
                    Mail = c.Mail,
                    Direccion = c.Direccion,
                    Puntos = c.Puntos
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ClienteResponseDTO> Create(ClienteCreateDTO dto)
        {
            var cliente = new Cliente
            {
                Nombre = dto.Nombre,
                SegundoNombre = dto.SegundoNombre,
                Apellido = dto.Apellido,
                SegundoApellido = dto.SegundoApellido,
                Documento = dto.Documento,
                Telefono = dto.Telefono,
                Mail = dto.Mail,
                Direccion = dto.Direccion
            };

            _context.Cliente.Add(cliente);
            await _context.SaveChangesAsync();

            return new ClienteResponseDTO
            {
                IdCliente = cliente.IdCliente,
                Nombre = cliente.Nombre,
                SegundoNombre = cliente.SegundoNombre ?? string.Empty,
                Apellido = cliente.Apellido,
                SegundoApellido = cliente.SegundoApellido ?? string.Empty,
                Documento = cliente.Documento,
                Telefono = cliente.Telefono,
                Mail = cliente.Mail,
                Direccion = cliente.Direccion,
                Puntos = cliente.Puntos
            };
        }

        public async Task<ClienteResponseDTO> RegisterForUser(
            int userId,
            ClienteCreateDTO dto)
        {
            var usuario = await _context.Usuario
                .SingleOrDefaultAsync(u => u.IdUsuario == userId);

            if (usuario == null)
                throw new InvalidOperationException("El usuario no existe.");

            if (usuario.Rol != "Cliente")
                throw new InvalidOperationException(
                    "Solo un usuario con rol Cliente puede registrar este perfil.");

            if (usuario.IdCliente.HasValue)
                throw new InvalidOperationException(
                    "El usuario ya está asociado a un cliente.");

            var cliente = new Cliente
            {
                Nombre = dto.Nombre,
                SegundoNombre = dto.SegundoNombre,
                Apellido = dto.Apellido,
                SegundoApellido = dto.SegundoApellido,
                Documento = dto.Documento,
                Telefono = dto.Telefono,
                Mail = dto.Mail,
                Direccion = dto.Direccion
            };

            _context.Cliente.Add(cliente);
            usuario.IdClienteNavigation = cliente;

            await _context.SaveChangesAsync();

            return new ClienteResponseDTO
            {
                IdCliente = cliente.IdCliente,
                Nombre = cliente.Nombre,
                SegundoNombre = cliente.SegundoNombre ?? string.Empty,
                Apellido = cliente.Apellido,
                SegundoApellido = cliente.SegundoApellido ?? string.Empty,
                Documento = cliente.Documento,
                Telefono = cliente.Telefono,
                Mail = cliente.Mail,
                Direccion = cliente.Direccion,
                Puntos = cliente.Puntos
            };
        }
        public async Task<ClienteResponseDTO?> GetForUser(int userId)
        {
            var usuario = await _context.Usuario
                .Include(u => u.IdClienteNavigation)
                .SingleOrDefaultAsync(u => u.IdUsuario == userId);

            if (usuario == null || usuario.IdClienteNavigation == null)
                return null;

            var cliente = usuario.IdClienteNavigation;

            return new ClienteResponseDTO
            {
                IdCliente = cliente.IdCliente,
                Nombre = cliente.Nombre,
                SegundoNombre = cliente.SegundoNombre ?? string.Empty,
                Apellido = cliente.Apellido,
                SegundoApellido = cliente.SegundoApellido ?? string.Empty,
                Documento = cliente.Documento,
                Telefono = cliente.Telefono,
                Mail = cliente.Mail,
                Direccion = cliente.Direccion,
                Puntos = cliente.Puntos
            };
        }
        public async Task<ClienteResponseDTO?> Update(int id, ClienteUpdateDTO dto)
        {
            var cliente = await _context.Cliente.FindAsync(id);

            if (cliente == null)
                return null;

            cliente.Nombre = dto.Nombre;
            cliente.SegundoNombre = dto.SegundoNombre;
            cliente.Apellido = dto.Apellido;
            cliente.SegundoApellido = dto.SegundoApellido;
            cliente.Documento = dto.Documento;
            cliente.Telefono = dto.Telefono;
            cliente.Mail = dto.Mail;
            cliente.Direccion = dto.Direccion;

            await _context.SaveChangesAsync();

            return new ClienteResponseDTO
            {
                IdCliente = cliente.IdCliente,
                Nombre = cliente.Nombre,
                SegundoNombre = cliente.SegundoNombre ?? string.Empty,
                Apellido = cliente.Apellido,
                SegundoApellido = cliente.SegundoApellido ?? string.Empty,
                Documento = cliente.Documento,
                Telefono = cliente.Telefono,
                Mail = cliente.Mail,
                Direccion = cliente.Direccion,
                Puntos = cliente.Puntos
            };
        }

        public async Task<bool> Delete(int id)
        {
            var cliente = await _context.Cliente.FindAsync(id);

            if (cliente == null)
                return false;

            var usuarios = await _context.Usuario
                .Where(u => u.IdCliente == id)
                .ToListAsync();

            foreach (var usuario in usuarios)
            {
                usuario.IdCliente = null;
            }

            _context.Cliente.Remove(cliente);

            await _context.SaveChangesAsync();

            return true;
        }
    }

}
