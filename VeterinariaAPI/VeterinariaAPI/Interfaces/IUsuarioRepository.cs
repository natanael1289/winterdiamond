using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Interfaces;

public interface IUsuarioRepository
{
    List<Usuario> GetAll();
    Usuario? GetById(int id);
    Usuario Create(Usuario usuario);
    bool Update(Usuario usuario);
    bool Delete(int id);
    bool CambiarRol(int id, string nuevoRol);
    bool VincularCliente(int idUsuario, int idCliente);
    Usuario? GetByNombreUsuario(string nombreUsuario);
}
