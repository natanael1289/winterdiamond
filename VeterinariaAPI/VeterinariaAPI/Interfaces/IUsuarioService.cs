using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using VeterinariaAPI.DTOs.Usuario;
using VeterinariaAPI.Models;
using VeterinariaAPI.Repositories;

namespace VeterinariaAPI.Interfaces;

public interface IUsuarioService
{
    List<UsuarioResponseDTO> GetAll();
    UsuarioResponseDTO? GetById(int id);
    UsuarioResponseDTO Create(UsuarioCreateDTO dto);
    UsuarioResponseDTO? Update(int id, UsuarioUpdateDTO dto);
    UsuarioResponseDTO? CambiarRol(int id, string nuevoRol);
    bool Delete(int id);
    bool VincularCliente(int idUsuario, int idCliente);
    LoginResponseDTO? Login(LoginDTO dto);
}
