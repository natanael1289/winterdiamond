using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Producto;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Repositories
{
    public class ProductoRepository
    {
        private readonly VeterinariaContext _context;

        public ProductoRepository(VeterinariaContext context)
        {
            _context = context;
        }

        public async Task<List<ProductoResponseDTO>> GetAll()
        {
            return await _context.Producto
                .Select(p => new ProductoResponseDTO
                {
                    IdProducto = p.IdProducto,
                    Nombre = p.Nombre,
                    Descripcion = p.Descripcion,
                    CostoCompra = p.CostoCompra,
                    PrecioVenta = p.PrecioVenta,
                    Stock = p.Stock,                    
                    IdCategoria = p.IdCategoria,
                    NombreCategoria = p.IdCategoriaNavigation.Nombre,
                    ImageUrl = p.ImageUrl
                })
                .ToListAsync();
        }

        public async Task<ProductoResponseDTO?> GetById(int id)
        {
            return await _context.Producto
                .Where(p => p.IdProducto == id)
                .Select(p => new ProductoResponseDTO
                {
                    IdProducto = p.IdProducto,
                    Nombre = p.Nombre,
                    Descripcion = p.Descripcion,
                    CostoCompra = p.CostoCompra,
                    PrecioVenta = p.PrecioVenta,
                    Stock = p.Stock,                    
                    IdCategoria = p.IdCategoria,
                    NombreCategoria = p.IdCategoriaNavigation.Nombre,
                    ImageUrl = p.ImageUrl
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ProductoResponseDTO?> Create(
            ProductoCreateDTO dto)
        {
            var categoria = await _context.Categoriaproducto
                .FindAsync(dto.IdCategoria);

            if (categoria == null)
                return null;

            var producto = new Producto
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                CostoCompra = dto.CostoCompra,
                PrecioVenta = dto.PrecioVenta,
                Stock = dto.Stock,                
                IdCategoria = dto.IdCategoria
            };

            _context.Producto.Add(producto);

            await _context.SaveChangesAsync();

            return new ProductoResponseDTO
            {
                IdProducto = producto.IdProducto,
                Nombre = producto.Nombre,
                Descripcion = producto.Descripcion,
                CostoCompra = producto.CostoCompra,
                PrecioVenta = producto.PrecioVenta,
                Stock = producto.Stock,                
                IdCategoria = producto.IdCategoria,
                NombreCategoria = categoria.Nombre
            };
        }

        public async Task<ProductoResponseDTO?> Update(
            int id, ProductoUpdateDTO dto)
        {
            var producto = await _context.Producto.FindAsync(id);

            if (producto == null)
                return null;

            var categoria = await _context.Categoriaproducto
                .FindAsync(dto.IdCategoria);

            if (categoria == null)
                return null;

            producto.Nombre = dto.Nombre;
            producto.Descripcion = dto.Descripcion;
            producto.CostoCompra = dto.CostoCompra;
            producto.PrecioVenta = dto.PrecioVenta;
            producto.Stock = dto.Stock;            
            producto.IdCategoria = dto.IdCategoria;

            await _context.SaveChangesAsync();

            return new ProductoResponseDTO
            {
                IdProducto = producto.IdProducto,
                Nombre = producto.Nombre,
                Descripcion = producto.Descripcion,
                CostoCompra = producto.CostoCompra,
                PrecioVenta = producto.PrecioVenta,
                Stock = producto.Stock,                
                IdCategoria = producto.IdCategoria,
                NombreCategoria = categoria.Nombre
            };
        }

        public async Task<bool> Delete(int id)
        {
            var producto = await _context.Producto.FindAsync(id);

            if (producto == null)
                return false;

            _context.Producto.Remove(producto);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateImage(
    int id,
    string imageUrl,
    string imageKey)
        {
            var producto = await _context.Producto.FindAsync(id);

            if (producto == null)
                return false;

            producto.ImageUrl = imageUrl;
            producto.ImageKey = imageKey;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}