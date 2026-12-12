using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Comun;
using VeterinariaAPI.DTOs.Producto;
using VeterinariaAPI.Models;
using VeterinariaAPI.Interfaces;

namespace VeterinariaAPI.Repositories
{
    public class ProductoRepository : IProductoRepository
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
                    StockMinimo = p.StockMinimo,
                    DiasEntregaProveedor = p.DiasEntregaProveedor,                    
                    IdCategoria = p.IdCategoria,
                    NombreCategoria = p.IdCategoriaNavigation.Nombre,
                    ImageUrl = p.ImageUrl
                })
                .ToListAsync();
        }

        public async Task<PaginaResultadoDTO<ProductoResponseDTO>> BuscarAsync(
            string? nombre,
            string? categoria,
            int pagina,
            int tamano)
        {
            IQueryable<Producto> query = _context.Producto.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(nombre))
            {
                var texto = nombre.Trim();

                query = query.Where(p =>
                    p.Nombre.Contains(texto) ||
                    (p.Descripcion != null && p.Descripcion.Contains(texto)));
            }

            if (!string.IsNullOrWhiteSpace(categoria))
            {
                var texto = categoria.Trim();

                query = query.Where(p =>
                    p.IdCategoriaNavigation.Nombre.Contains(texto));
            }

            return await Paginacion.PaginarAsync(
                query
                    .OrderBy(p => p.Nombre)
                    .ThenBy(p => p.IdProducto)
                    .Select(p => new ProductoResponseDTO
                    {
                        IdProducto = p.IdProducto,
                        Nombre = p.Nombre,
                        Descripcion = p.Descripcion,
                        CostoCompra = p.CostoCompra,
                        PrecioVenta = p.PrecioVenta,
                        Stock = p.Stock,
                        StockMinimo = p.StockMinimo,
                        DiasEntregaProveedor = p.DiasEntregaProveedor,
                        IdCategoria = p.IdCategoria,
                        NombreCategoria = p.IdCategoriaNavigation.Nombre,
                        ImageUrl = p.ImageUrl
                    }),
                pagina,
                tamano);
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
                    StockMinimo = p.StockMinimo,
                    DiasEntregaProveedor = p.DiasEntregaProveedor,                    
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
                StockMinimo = dto.StockMinimo,
                DiasEntregaProveedor = dto.DiasEntregaProveedor,                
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
                StockMinimo = producto.StockMinimo,
                DiasEntregaProveedor = producto.DiasEntregaProveedor,                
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
            producto.StockMinimo = dto.StockMinimo;
            producto.DiasEntregaProveedor = dto.DiasEntregaProveedor;            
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
                StockMinimo = producto.StockMinimo,
                DiasEntregaProveedor = producto.DiasEntregaProveedor,                
                IdCategoria = producto.IdCategoria,
                NombreCategoria = categoria.Nombre
            };
        }

        public async Task<List<ProductoInventarioDTO>> GetInventario()
        {
            var desde = DateTime.Today.AddDays(-30);

            var ventas = await _context.Detalleventa
                .Where(d => d.IdVentaNavigation.Fecha >= desde)
                .GroupBy(d => d.IdProducto)
                .Select(g => new
                {
                    IdProducto = g.Key,
                    Cantidad = g.Sum(d => d.Cantidad)
                })
                .ToDictionaryAsync(x => x.IdProducto, x => x.Cantidad);

            var productos = await _context.Producto
                .Select(p => new
                {
                    p.IdProducto,
                    p.Nombre,
                    p.Stock,
                    p.StockMinimo,
                    p.DiasEntregaProveedor,
                    p.CostoCompra,
                    p.PrecioVenta,
                    NombreCategoria = p.IdCategoriaNavigation.Nombre
                })
                .ToListAsync();

            var compras = await _context.Detallecompra
                .Select(d => new
                {
                    d.IdProducto,
                    d.IdDetalleCompra,
                    d.IdCompraNavigation.Fecha,
                    d.IdCompraNavigation.IdProveedor,
                    NombreProveedor = d.IdCompraNavigation.IdProveedorNavigation.Nombre
                })
                .ToListAsync();

            var ultimoProveedor = compras
                .GroupBy(d => d.IdProducto)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(d => d.Fecha)
                          .ThenByDescending(d => d.IdDetalleCompra)
                          .First());

            var proveedorPorDefecto = await _context.Proveedor
                .OrderBy(p => p.IdProveedor)
                .Select(p => new { p.IdProveedor, p.Nombre })
                .FirstOrDefaultAsync();

            var resultado = new List<ProductoInventarioDTO>();

            foreach (var p in productos)
            {
                var vendidos = ventas.TryGetValue(p.IdProducto, out var cantidad)
                    ? cantidad
                    : 0;

                var promedio = vendidos / 30m;
                var demandaEntrega = promedio * p.DiasEntregaProveedor;
                var seguridad = (int)Math.Ceiling(demandaEntrega * 0.5m);
                var punto = (int)Math.Ceiling(demandaEntrega + seguridad);
                var cobertura = promedio > 0
                    ? (int?)Math.Ceiling(p.Stock / promedio)
                    : null;

                var recomendada = promedio > 0
                    ? Math.Max(
                        0,
                        (int)Math.Ceiling(promedio * (p.DiasEntregaProveedor + 30)) - p.Stock)
                    : Math.Max(0, p.StockMinimo - p.Stock);

                string estado;
                string etiqueta;

                if (p.Stock <= 0)
                {
                    estado = "SinStock";
                    etiqueta = "Sin stock";
                }
                else if (p.Stock <= 2 ||
                         (cobertura.HasValue && cobertura.Value <= p.DiasEntregaProveedor))
                {
                    estado = "Critico";
                    etiqueta = "Crítico";
                }
                else if (p.Stock <= Math.Max(p.StockMinimo, punto) ||
                         (cobertura.HasValue && cobertura.Value <= p.DiasEntregaProveedor + 7))
                {
                    estado = "Reponer";
                    etiqueta = "Reponer";
                }
                else
                {
                    estado = "Adecuado";
                    etiqueta = "Adecuado";
                }

                int? proveedorId = proveedorPorDefecto?.IdProveedor;
                string? proveedorNombre = proveedorPorDefecto?.Nombre;

                if (ultimoProveedor.TryGetValue(p.IdProducto, out var ultimo))
                {
                    proveedorId = ultimo.IdProveedor;
                    proveedorNombre = ultimo.NombreProveedor;
                }

                resultado.Add(new ProductoInventarioDTO
                {
                    IdProducto = p.IdProducto,
                    Nombre = p.Nombre,
                    NombreCategoria = p.NombreCategoria,
                    CostoCompra = p.CostoCompra,
                    PrecioVenta = p.PrecioVenta,
                    Stock = p.Stock,
                    StockMinimo = p.StockMinimo,
                    DiasEntregaProveedor = p.DiasEntregaProveedor,
                    Vendidos30Dias = vendidos,
                    PromedioDiario = Math.Round(promedio, 2),
                    DiasCobertura = cobertura,
                    StockSeguridad = seguridad,
                    PuntoPedido = punto,
                    CantidadRecomendada = recomendada,
                    Estado = estado,
                    EstadoEtiqueta = etiqueta,
                    ProveedorSugeridoId = proveedorId,
                    ProveedorSugeridoNombre = proveedorNombre
                });
            }

            var orden = new Dictionary<string, int>
            {
                ["SinStock"] = 0,
                ["Critico"] = 1,
                ["Reponer"] = 2,
                ["Adecuado"] = 3
            };

            return resultado
                .OrderBy(x => orden[x.Estado])
                .ThenBy(x => x.DiasCobertura ?? int.MaxValue)
                .ThenBy(x => x.Nombre)
                .ToList();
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
