using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Favorito;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Repositories
{
    public class FavoritoRepository
    {
        private readonly VeterinariaContext _context;

        public FavoritoRepository(VeterinariaContext context)
        {
            _context = context;
        }

        public async Task<List<FavoritoResponseDTO>> GetAll()
        {
            return await _context.Favorito
                .Select(f => new FavoritoResponseDTO
                {
                    IdFavorito = f.IdFavorito,
                    IdCliente = f.IdCliente,
                    NombreCliente = f.IdClienteNavigation.Nombre
                        + " " + f.IdClienteNavigation.Apellido,
                    IdProducto = f.IdProducto,
                    NombreProducto = f.IdProductoNavigation.Nombre
                })
                .ToListAsync();
        }

        public async Task<FavoritoResponseDTO?> GetById(int id)
        {
            return await _context.Favorito
                .Where(f => f.IdFavorito == id)
                .Select(f => new FavoritoResponseDTO
                {
                    IdFavorito = f.IdFavorito,
                    IdCliente = f.IdCliente,
                    NombreCliente = f.IdClienteNavigation.Nombre
                        + " " + f.IdClienteNavigation.Apellido,
                    IdProducto = f.IdProducto,
                    NombreProducto = f.IdProductoNavigation.Nombre
                })
                .FirstOrDefaultAsync();
        }

        public async Task<FavoritoResponseDTO?> Create(
            FavoritoCreateDTO dto)
        {
            var cliente = await _context.Cliente
                .FindAsync(dto.IdCliente);

            if (cliente == null)
                return null;

            var producto = await _context.Producto
                .FindAsync(dto.IdProducto);

            if (producto == null)
                return null;

            bool existe = await _context.Favorito.AnyAsync(f =>
                f.IdCliente == dto.IdCliente &&
                f.IdProducto == dto.IdProducto);

            if (existe)
                return null;

            var favorito = new Favorito
            {
                IdCliente = dto.IdCliente,
                IdProducto = dto.IdProducto
            };

            _context.Favorito.Add(favorito);
            await _context.SaveChangesAsync();

            return await GetById(favorito.IdFavorito);
        }

        public async Task<FavoritoResponseDTO?> Update(
            int id, FavoritoUpdateDTO dto)
        {
            var favorito = await _context.Favorito.FindAsync(id);

            if (favorito == null)
                return null;

            var cliente = await _context.Cliente
                .FindAsync(dto.IdCliente);

            if (cliente == null)
                return null;

            var producto = await _context.Producto
                .FindAsync(dto.IdProducto);

            if (producto == null)
                return null;

            bool duplicado = await _context.Favorito.AnyAsync(f =>
                f.IdFavorito != id &&
                f.IdCliente == dto.IdCliente &&
                f.IdProducto == dto.IdProducto);

            if (duplicado)
                return null;

            favorito.IdCliente = dto.IdCliente;
            favorito.IdProducto = dto.IdProducto;

            await _context.SaveChangesAsync();

            return await GetById(id);
        }

        public async Task<bool> Delete(int id)
        {
            var favorito = await _context.Favorito.FindAsync(id);

            if (favorito == null)
                return false;

            _context.Favorito.Remove(favorito);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}