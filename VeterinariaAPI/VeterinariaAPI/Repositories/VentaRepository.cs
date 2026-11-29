using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Venta;
using VeterinariaAPI.Models;
using System.Data;

namespace VeterinariaAPI.Repositories
{
    public class VentaRepository
    {
        private readonly VeterinariaContext _context;

        public VentaRepository(VeterinariaContext context)
        {
            _context = context;
        }

        public async Task<List<VentaResponseDTO>> GetAll()
        {
            return await _context.Venta
                .Select(v => new VentaResponseDTO
                {
                    IdVenta = v.IdVenta,
                    Fecha = v.Fecha,
                    Total = v.Total,
                    IdCliente = v.IdCliente,
                    NombreCliente = v.IdClienteNavigation == null
                        ? null
                        : v.IdClienteNavigation.Nombre + " "
                            + v.IdClienteNavigation.Apellido
                })
                .ToListAsync();
        }

        public async Task<VentaResponseDTO?> GetById(int id)
        {
            return await _context.Venta
                .Where(v => v.IdVenta == id)
                .Select(v => new VentaResponseDTO
                {
                    IdVenta = v.IdVenta,
                    Fecha = v.Fecha,
                    Total = v.Total,
                    IdCliente = v.IdCliente,
                    NombreCliente = v.IdClienteNavigation == null
                        ? null
                        : v.IdClienteNavigation.Nombre + " "
                            + v.IdClienteNavigation.Apellido
                })
                .FirstOrDefaultAsync();
        }

        public async Task<VentaResponseDTO?> Create(VentaCreateDTO dto)
        {
            if (dto.IdCliente.HasValue)
            {
                var cliente = await _context.Cliente
                    .FindAsync(dto.IdCliente.Value);

                if (cliente == null)
                    return null;
            }

            var venta = new Venta
            {
                Fecha = dto.Fecha,
                Total = dto.Total,
                IdCliente = dto.IdCliente
            };

            _context.Venta.Add(venta);
            await _context.SaveChangesAsync();

            return await GetById(venta.IdVenta);
        }

        //public async Task<VentaResponseDTO?> Update(
        //    int id, VentaUpdateDTO dto)
        //{
        //    var venta = await _context.Venta.FindAsync(id);

        //    if (venta == null)
        //        return null;            

        //    if (dto.IdCliente.HasValue)
        //    {
        //        var cliente = await _context.Cliente
        //            .FindAsync(dto.IdCliente.Value);

        //        if (cliente == null)
        //            return null;
        //    }

        //    venta.Fecha = dto.Fecha;
        //    venta.Total = dto.Total;
        //    venta.IdCliente = dto.IdCliente;            

        //    await _context.SaveChangesAsync();

        //    return await GetById(id);
        //}

        public async Task<bool> Delete(int id)
        {
            var venta = await _context.Venta.FindAsync(id);

            if (venta == null)
                return false;

            _context.Venta.Remove(venta);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<VentaResponseDTO> Comprar(int idCliente)
        {
            await using var transaccion = await _context.Database
                .BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                // Buscar el carrito del cliente con sus productos
                var carrito = await _context.Carrito
                    .Include(c => c.Detallecarrito)
                        .ThenInclude(d => d.IdProductoNavigation)
                    .FirstOrDefaultAsync(c => c.IdCliente == idCliente);

                if (carrito == null)
                    throw new InvalidOperationException(
                        "No se encontró el carrito del cliente.");

                if (!carrito.Detallecarrito.Any())
                    throw new InvalidOperationException(
                        "El carrito está vacío.");

                // Validar cantidades y stock antes de modificar nada
                foreach (var detalle in carrito.Detallecarrito)
                {
                    var producto = detalle.IdProductoNavigation;

                    if (detalle.Cantidad <= 0)
                        throw new InvalidOperationException(
                            $"La cantidad del producto {producto.Nombre} no es válida.");

                    if (producto.Stock < detalle.Cantidad)
                        throw new InvalidOperationException(
                            $"No hay stock suficiente de {producto.Nombre}. " +
                            $"Stock disponible: {producto.Stock}.");
                }

                // Crear la venta
                var venta = new Venta
                {
                    Fecha = DateTime.Now,
                    IdCliente = idCliente,
                    Total = 0
                };

                // Generar los detalles y descontar el stock
                foreach (var detalle in carrito.Detallecarrito)
                {
                    var producto = detalle.IdProductoNavigation;

                    decimal subtotal = producto.PrecioVenta * detalle.Cantidad;

                    var detalleVenta = new Detalleventa
                    {
                        IdProducto = producto.IdProducto,
                        Cantidad = detalle.Cantidad,
                        PrecioVenta = producto.PrecioVenta,
                        Subtotal = subtotal
                    };

                    venta.Detalleventa.Add(detalleVenta);

                    producto.Stock -= detalle.Cantidad;

                    venta.Total += subtotal;
                }

                _context.Venta.Add(venta);

                // Vaciar el carrito
                _context.Detallecarrito.RemoveRange(carrito.Detallecarrito);

                // Guardar todos los cambios
                await _context.SaveChangesAsync();

                await transaccion.CommitAsync();

                return (await GetById(venta.IdVenta))!;
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }
        }
    }
}