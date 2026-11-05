using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Repositories;

public class UsuarioRepository
{
    private readonly VeterinariaContext _context;

    public UsuarioRepository(VeterinariaContext context)
    {
        _context = context;
    }

    public List<Usuario> GetAll()
    {
        return _context.Usuario.AsNoTracking().ToList();
    }

    public Usuario? GetById(int id)
    {
        return _context.Usuario.Find(id);
    }

    public Usuario Create(Usuario usuario)
    {
        ValidarUsuario(usuario, null);
        _context.Usuario.Add(usuario);
        _context.SaveChanges();
        return usuario;
    }

    public bool Update(Usuario usuario)
    {
        ValidarUsuario(usuario, usuario.IdUsuario);

        _context.Usuario.Update(usuario);
        _context.SaveChanges();

        return true;
    }

    public bool Delete(int id)
    {
        var usuario = GetById(id);

        if (usuario == null)
            return false;

        _context.Usuario.Remove(usuario);
        _context.SaveChanges();

        return true;
    }
    
public bool CambiarRol(int id, string nuevoRol)
    {
        var usuario = _context.Usuario.Find(id);

        if (usuario == null)
        {
            return false;
        }

        // Guardar el rol anterior por si ocurre un error.
        var rolAnterior = usuario.Rol;

        usuario.Rol = nuevoRol;

        try
        {
            // Validar el usuario con el nuevo rol.
            ValidarUsuario(usuario, usuario.IdUsuario);

            _context.SaveChanges();

            return true;
        }
        catch
        {
            // Restaurar el rol anterior si la validación falla.
            usuario.Rol = rolAnterior;
            throw;
        }
    }

    public bool VincularCliente(int idUsuario, int idCliente)
    {
        var usuario = GetById(idUsuario);

        if (usuario == null)
            return false;

        if (usuario.Rol != "Cliente")
        {
            throw new InvalidOperationException(
                "Solamente se pueden vincular cuentas con rol Cliente.");
        }

        if (usuario.IdCliente.HasValue)
        {
            throw new InvalidOperationException(
                "Esta cuenta ya está vinculada a un cliente.");
        }

        if (!_context.Cliente.Any(c => c.IdCliente == idCliente))
        {
            throw new InvalidOperationException(
                "No se encontró el cliente indicado.");
        }

        if (_context.Usuario.Any(u => u.IdCliente == idCliente))
        {
            throw new InvalidOperationException(
                "Este cliente ya tiene una cuenta de usuario vinculada.");
        }

        usuario.IdCliente = idCliente;

        _context.SaveChanges();

        return true;
    }
    private void ValidarUsuario(Usuario usuario, int? idActual)
    {
        if (_context.Usuario.Any(u =>
            u.NombreUsuario == usuario.NombreUsuario &&
            u.IdUsuario != idActual))
        {
            throw new InvalidOperationException(
                "Ya existe un usuario con ese nombre.");
        }

        var rolesPermitidos = new[]
    {
        "Administrador",
        "Veterinario",
        "Recepcionista",
        "Empleado",
        "Cliente"
        };

        var rolValido = rolesPermitidos.FirstOrDefault(
            r => string.Equals(
                r,
                usuario.Rol,
                StringComparison.OrdinalIgnoreCase
            )
        );

        if (rolValido == null)
        {
            throw new InvalidOperationException("El rol no es válido.");
        }

        // Guardar el rol con la capitalización esperada.
        usuario.Rol = rolValido;


        if (usuario.IdCliente.HasValue && usuario.IdEmpleado.HasValue)
        {
            throw new InvalidOperationException(
                "El usuario no puede estar asociado a un cliente y a un empleado al mismo tiempo.");
        }

        if (usuario.IdCliente.HasValue &&
            !_context.Cliente.Any(c => c.IdCliente == usuario.IdCliente.Value))
        {
            throw new InvalidOperationException("El cliente indicado no existe.");
        }

        if (usuario.IdEmpleado.HasValue &&
            !_context.Empleado.Any(e => e.IdEmpleado == usuario.IdEmpleado.Value))
        {
            throw new InvalidOperationException("El empleado indicado no existe.");
        }

        if (usuario.Rol == "Cliente" && usuario.IdEmpleado.HasValue)
        {
            throw new InvalidOperationException(
                "Un usuario Cliente no puede estar asociado a un empleado.");
        }

        if ((usuario.Rol == "Veterinario" || usuario.Rol == "Empleado") &&
            (!usuario.IdEmpleado.HasValue || usuario.IdCliente.HasValue))
        {
            throw new InvalidOperationException(
                "El usuario debe estar asociado a un empleado.");
        }

        if (usuario.Rol == "Administrador" &&
            (usuario.IdCliente.HasValue || usuario.IdEmpleado.HasValue))
        {
            throw new InvalidOperationException(
                "El administrador no debe estar asociado a un cliente ni a un empleado.");
        }

        if (usuario.IdCliente.HasValue &&
            _context.Usuario.Any(u =>
                u.IdCliente == usuario.IdCliente &&
                u.IdUsuario != idActual))
        {
            throw new InvalidOperationException(
                "Ese cliente ya tiene una cuenta de usuario.");
        }

        if (usuario.IdEmpleado.HasValue &&
            _context.Usuario.Any(u =>
                u.IdEmpleado == usuario.IdEmpleado &&
                u.IdUsuario != idActual))
        {
            throw new InvalidOperationException(
                "Ese empleado ya tiene una cuenta de usuario.");
        }
    }

    public Usuario? GetByNombreUsuario(string nombreUsuario)
    {
        return _context.Usuario
            .AsNoTracking()
            .FirstOrDefault(u => u.NombreUsuario == nombreUsuario);
    }

}

