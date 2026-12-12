using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.CategoriaProducto;
using VeterinariaAPI.Models;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Repositories
{
    public class CategoriaProductoRepository : ICategoriaProductoRepository
    {
        private readonly VeterinariaContext _context;

        public CategoriaProductoRepository(VeterinariaContext context)
        {
            _context = context;
        }

        public async Task<List<CategoriaProductoResponseDTO>> GetAll()
        {
            return await _context.Categoriaproducto
                .Select(c => new CategoriaProductoResponseDTO
                {
                    IdCategoria = c.IdCategoria,
                    Nombre = c.Nombre,
                    Descripcion = c.Descripcion
                })
                .ToListAsync();
        }

        public async Task<CategoriaProductoResponseDTO?> GetById(int id)
        {
            return await _context.Categoriaproducto
                .Where(c => c.IdCategoria == id)
                .Select(c => new CategoriaProductoResponseDTO
                {
                    IdCategoria = c.IdCategoria,
                    Nombre = c.Nombre,
                    Descripcion = c.Descripcion
                })
                .FirstOrDefaultAsync();
        }

        public async Task<CategoriaProductoResponseDTO> Create(
            CategoriaProductoCreateDTO dto)
        {
            var categoria = new Categoriaproducto
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion
            };

            _context.Categoriaproducto.Add(categoria);

            await _context.SaveChangesAsync();

            return new CategoriaProductoResponseDTO
            {
                IdCategoria = categoria.IdCategoria,
                Nombre = categoria.Nombre,
                Descripcion = categoria.Descripcion
            };
        }

        public async Task<CategoriaProductoResponseDTO?> Update(
            int id, CategoriaProductoUpdateDTO dto)
        {
            var categoria = await _context.Categoriaproducto.FindAsync(id);

            if (categoria == null)
                return null;

            categoria.Nombre = dto.Nombre;
            categoria.Descripcion = dto.Descripcion;

            await _context.SaveChangesAsync();

            return new CategoriaProductoResponseDTO
            {
                IdCategoria = categoria.IdCategoria,
                Nombre = categoria.Nombre,
                Descripcion = categoria.Descripcion
            };
        }

        public async Task<bool> Delete(int id)
        {
            var categoria = await _context.Categoriaproducto.FindAsync(id);

            if (categoria == null)
                return false;

            _context.Categoriaproducto.Remove(categoria);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
