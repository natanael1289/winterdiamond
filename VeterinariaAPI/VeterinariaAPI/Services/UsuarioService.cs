using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using VeterinariaAPI.DTOs.Usuario;
using VeterinariaAPI.Models;
using VeterinariaAPI.Repositories;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IConfiguration _configuration;
    private readonly IUsuarioRepository _repository;
    private readonly PasswordHasher<Usuario> _passwordHasher = new();

    public UsuarioService(IUsuarioRepository repository, IConfiguration configuration)
    {
        _repository = repository;
        _configuration = configuration;
    }

    public List<UsuarioResponseDTO> GetAll()
    {
        return _repository.GetAll().Select(Mapear).ToList();
    }

    public UsuarioResponseDTO? GetById(int id)
    {
        var usuario = _repository.GetById(id);
        return usuario == null ? null : Mapear(usuario);
    }

    public UsuarioResponseDTO Create(UsuarioCreateDTO dto)
    {
        var usuario = new Usuario
        {
            NombreUsuario = dto.NombreUsuario,
            Rol = dto.Rol,
            IdCliente = dto.IdCliente,
            IdEmpleado = dto.IdEmpleado,
            Activo = true
        };

        usuario.PasswordHash = _passwordHasher.HashPassword(usuario, dto.PasswordHash);


        return Mapear(_repository.Create(usuario));
    }

    public UsuarioResponseDTO? Update(int id, UsuarioUpdateDTO dto)
    {
        var usuario = _repository.GetById(id);

        if (usuario == null)
            return null;

        usuario.NombreUsuario = dto.NombreUsuario;
        usuario.Rol = dto.Rol;
        usuario.IdCliente = dto.IdCliente;
        usuario.IdEmpleado = dto.IdEmpleado;
        usuario.Activo = dto.Activo;

        if (!string.IsNullOrWhiteSpace(dto.PasswordHash))
        {
            usuario.PasswordHash = _passwordHasher.HashPassword(usuario, dto.PasswordHash);
        }

        _repository.Update(usuario);

        return Mapear(usuario);
    }



    public UsuarioResponseDTO? CambiarRol(int id, string nuevoRol)
    {
        var usuario = _repository.GetById(id);

        if (usuario == null)
            return null;

        if (nuevoRol != "Cliente" &&
            nuevoRol != "Empleado" &&
            nuevoRol != "Recepcionista" &&
            nuevoRol != "Veterinario")
        {
            throw new InvalidOperationException(
                "El rol debe ser Cliente, Empleado, Recepcionista o Veterinario.");
        }

        if (usuario.Rol == "Administrador")
        {
            throw new InvalidOperationException(
                "No se puede modificar el rol de un administrador desde esta opción.");
        }

        var cambiado = _repository.CambiarRol(id, nuevoRol);

        if (!cambiado)
            return null;

        return Mapear(usuario);
    }



    public bool Delete(int id)
    {
        return _repository.Delete(id);
    }

    private static UsuarioResponseDTO Mapear(Usuario usuario)
    {
        return new UsuarioResponseDTO
        {
            IdUsuario = usuario.IdUsuario,
            NombreUsuario = usuario.NombreUsuario,
            Rol = usuario.Rol,
            IdCliente = usuario.IdCliente,
            IdEmpleado = usuario.IdEmpleado,
            Activo = usuario.Activo
        };
    }

    public bool VincularCliente(int idUsuario, int idCliente)
    {
        return _repository.VincularCliente(idUsuario, idCliente);
    }

    public LoginResponseDTO? Login(LoginDTO dto)
    {
        var usuario = _repository.GetByNombreUsuario(dto.NombreUsuario);

        if (usuario == null || !usuario.Activo)
            return null;

        var resultado = _passwordHasher.VerifyHashedPassword(
            usuario,
            usuario.PasswordHash,
            dto.PasswordHash);

        if (resultado == PasswordVerificationResult.Failed)
            return null;

        var key = _configuration["Jwt:Key"]!;
        var issuer = _configuration["Jwt:Issuer"]!;
        var audience = _configuration["Jwt:Audience"]!;

        var minutos = int.Parse(
            _configuration["Jwt:ExpirationMinutes"] ?? "60");

        var expiracion = DateTime.UtcNow.AddMinutes(minutos);

        var claims = new List<Claim>
    {
        new Claim(
            ClaimTypes.NameIdentifier,
            usuario.IdUsuario.ToString()),

        new Claim(ClaimTypes.Name, usuario.NombreUsuario),
        new Claim(ClaimTypes.Role, usuario.Rol)
    };

        if (usuario.IdCliente.HasValue)
        {
            claims.Add(new Claim(
                "IdCliente",
                usuario.IdCliente.Value.ToString()));
        }

        if (usuario.IdEmpleado.HasValue)
        {
            claims.Add(new Claim(
                "IdEmpleado",
                usuario.IdEmpleado.Value.ToString()));
        }

        var credenciales = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiracion,
            signingCredentials: credenciales);

        return new LoginResponseDTO
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Expira = expiracion,
            IdUsuario = usuario.IdUsuario,
            NombreUsuario = usuario.NombreUsuario,
            Rol = usuario.Rol,
            IdCliente = usuario.IdCliente,
            IdEmpleado = usuario.IdEmpleado
        };
    }

}
