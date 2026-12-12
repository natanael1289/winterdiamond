using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Favorito;
using VeterinariaAPI.Models;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Repositories
{
    public class FavoritoRepository : IFavoritoRepository
    {
        private readonly VeterinariaContext _context;

        public FavoritoRepository(VeterinariaContext context)
        {
            _context = context;
        }

        private static readonly Expression<Func<Favorito, FavoritoResponseDTO>> Proyeccion =
            f => new FavoritoResponseDTO
            {
                IdFavorito = f.IdFavorito,
                IdCliente = f.IdCliente,
                NombreCliente = f.IdClienteNavigation.Nombre
                    + " " + f.IdClienteNavigation.Apellido,
                IdProducto = f.IdProducto,
                NombreProducto = f.IdProductoNavigation.Nombre,
                PrecioVenta = f.IdProductoNavigation.PrecioVenta,
                ImageUrl = f.IdProductoNavigation.ImageUrl
            };

        public async Task<List<FavoritoResponseDTO>> GetAll()
        {
            return await _context.Favorito
                .Select(Proyeccion)
                .ToListAsync();
        }

        public async Task<List<FavoritoResponseDTO>> GetByCliente(int idCliente)
        {
            return await _context.Favorito
                .Where(f => f.IdCliente == idCliente)
                .Select(Proyeccion)
                .ToListAsync();
        }

        public async Task<FavoritoResponseDTO?> GetById(int id)
        {
            return await _context.Favorito
                .Where(f => f.IdFavorito == id)
                .Select(Proyeccion)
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

        public async Task<FavoritoResponseDTO?> CreateForCliente(
            int idCliente, int idProducto)
        {
            var producto = await _context.Producto
                .FindAsync(idProducto);

            if (producto == null)
                return null;

            bool existe = await _context.Favorito.AnyAsync(f =>
                f.IdCliente == idCliente &&
                f.IdProducto == idProducto);

            if (existe)
                return null;

            var favorito = new Favorito
            {
                IdCliente = idCliente,
                IdProducto = idProducto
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

        public async Task<bool> DeleteByCliente(int idCliente, int idProducto)
        {
            var favorito = await _context.Favorito
                .FirstOrDefaultAsync(f =>
                    f.IdCliente == idCliente &&
                    f.IdProducto == idProducto);

            if (favorito == null)
                return false;

            _context.Favorito.Remove(favorito);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
