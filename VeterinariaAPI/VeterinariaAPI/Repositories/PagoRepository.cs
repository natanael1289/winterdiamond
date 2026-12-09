using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Text.Json;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Pago;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Repositories
{
    public class PagoRepository
    {
        private readonly VeterinariaContext _context;

        public PagoRepository(VeterinariaContext context)
        {
            _context = context;
        }

        // ======================================================
        // OBTENER PRODUCTOS PARA PAGAR DESDE EL CARRITO
        // ======================================================

        public async Task<CarritoPagoSnapshotDTO?> ObtenerCarritoSnapshotAsync(
            int idCliente)
        {
            var carrito = await _context.Carrito
                .Include(c => c.IdClienteNavigation)
                .Include(c => c.Detallecarrito)
                    .ThenInclude(d => d.IdProductoNavigation)
                .FirstOrDefaultAsync(c => c.IdCliente == idCliente);

            // Verificar que el carrito exista y tenga productos.
            if (carrito == null || carrito.Detallecarrito.Count == 0)
                return null;

            var items = new List<PagoItemSnapshotDTO>();

            foreach (var detalle in carrito.Detallecarrito)
            {
                var producto = detalle.IdProductoNavigation;

                // Validar la cantidad solicitada.
                if (detalle.Cantidad <= 0)
                {
                    throw new InvalidOperationException(
                        $"La cantidad de {producto.Nombre} no es válida.");
                }

                // Validar el stock disponible.
                if (producto.Stock < detalle.Cantidad)
                {
                    throw new InvalidOperationException(
                        $"No hay stock suficiente de {producto.Nombre}. " +
                        $"Stock disponible: {producto.Stock}.");
                }

                // Validar el precio del producto.
                if (producto.PrecioVenta <= 0)
                {
                    throw new InvalidOperationException(
                        $"El precio de {producto.Nombre} no es válido.");
                }

                // Agregar el producto al resumen del pago.
                items.Add(new PagoItemSnapshotDTO
                {
                    IdProducto = producto.IdProducto,
                    Nombre = producto.Nombre,
                    Cantidad = detalle.Cantidad,
                    PrecioUnitario = producto.PrecioVenta,
                    Subtotal = producto.PrecioVenta * detalle.Cantidad
                });
            }

            // Calcular el total de la compra.
            var total = items.Sum(i => i.Subtotal);

            if (total <= 0)
            {
                throw new InvalidOperationException(
                    "El total del carrito debe ser mayor a cero.");
            }

            return new CarritoPagoSnapshotDTO
            {
                Items = items,
                Total = total,
                Email = carrito.IdClienteNavigation?.Mail
            };
        }


        // ======================================================
        // OBTENER PRODUCTO PARA COMPRA DIRECTA (COMPRAR AHORA)
        // ======================================================

        public async Task<CarritoPagoSnapshotDTO?>
            ObtenerCompraDirectaSnapshotAsync(
                int idCliente,
                int idProducto,
                int cantidad)
        {
            // Validar el identificador del producto.
            if (idProducto <= 0)
            {
                throw new InvalidOperationException(
                    "El producto seleccionado no es válido.");
            }

            // Validar la cantidad solicitada.
            if (cantidad <= 0)
            {
                throw new InvalidOperationException(
                    "La cantidad debe ser mayor a cero.");
            }

            // Buscar al cliente autenticado.
            var cliente = await _context.Set<Cliente>()
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdCliente == idCliente);

            if (cliente == null)
            {
                throw new KeyNotFoundException(
                    "No se encontró el cliente.");
            }

            // Buscar el producto seleccionado.
            var producto = await _context.Producto
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.IdProducto == idProducto);

            if (producto == null)
            {
                throw new KeyNotFoundException(
                    "El producto seleccionado no existe.");
            }

            // Validar que exista stock suficiente.
            if (producto.Stock < cantidad)
            {
                throw new InvalidOperationException(
                    $"No hay stock suficiente de {producto.Nombre}. " +
                    $"Stock disponible: {producto.Stock}.");
            }

            // Validar el precio registrado en la base de datos.
            if (producto.PrecioVenta <= 0)
            {
                throw new InvalidOperationException(
                    $"El precio de {producto.Nombre} no es válido.");
            }

            // Calcular el subtotal de la compra directa.
            decimal subtotal = producto.PrecioVenta * cantidad;

            // Crear el detalle del producto seleccionado.
            var items = new List<PagoItemSnapshotDTO>
    {
        new PagoItemSnapshotDTO
        {
            IdProducto = producto.IdProducto,
            Nombre = producto.Nombre,
            Cantidad = cantidad,
            PrecioUnitario = producto.PrecioVenta,
            Subtotal = subtotal
        }
    };

            // Devolver el resumen de la compra directa.
            return new CarritoPagoSnapshotDTO
            {
                Items = items,
                Total = subtotal,
                Email = cliente.Mail
            };
        }







        public async Task CrearAsync(Pago pago)
        {
            _context.Pago.Add(pago);
            await _context.SaveChangesAsync();
        }

        public async Task GuardarAsync(Pago pago)
        {
            await _context.SaveChangesAsync();
        }

        public async Task<Pago?> GetByIdAsync(int id)
        {
            return await _context.Pago
                .FirstOrDefaultAsync(p => p.IdPago == id);
        }

        public async Task<Pago?> GetByOrderIdAsync(string orderId)
        {
            return await _context.Pago
                .FirstOrDefaultAsync(p => p.MercadoPagoOrderId == orderId);
        }

        public async Task<List<Pago>> GetByClienteAsync(int idCliente)
        {
            return await _context.Pago
                .Where(p => p.IdCliente == idCliente)
                .OrderByDescending(p => p.FechaCreacion)
                .ToListAsync();
        }

        public async Task<List<Pago>> GetAllAsync()
        {
            return await _context.Pago
                .OrderByDescending(p => p.FechaCreacion)
                .ToListAsync();
        }

        public async Task<Pago> AprobarPagoAsync(
            Pago pago,
            string? estadoMercadoPago,
            string? estadoDetalle)
        {
            await using var transaccion = await _context.Database
                .BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                await _context.Entry(pago).ReloadAsync();

                pago.EstadoMercadoPago = estadoMercadoPago
                    ?? pago.EstadoMercadoPago;

                pago.EstadoDetalle = estadoDetalle
                    ?? pago.EstadoDetalle;

                pago.FechaActualizacion = DateTime.Now;

                if (pago.IdVenta.HasValue)
                {
                    pago.Estado = "PAGADO";

                    await _context.SaveChangesAsync();
                    await transaccion.CommitAsync();

                    return pago;
                }

                var items = DeserializarItems(pago.ItemsJson);

                if (items.Count == 0)
                {
                    pago.Estado = "PAGADO";
                    pago.EstadoDetalle = "PAGO_APROBADO_SIN_DETALLE";
                    pago.FechaActualizacion = DateTime.Now;

                    await _context.SaveChangesAsync();
                    await transaccion.CommitAsync();

                    return pago;
                }

                var idsProductos = items
                    .Select(i => i.IdProducto)
                    .Distinct()
                    .ToList();

                var productos = await _context.Producto
                    .Where(p => idsProductos.Contains(p.IdProducto))
                    .ToDictionaryAsync(p => p.IdProducto);

                var faltante = items.FirstOrDefault(i =>
                    !productos.ContainsKey(i.IdProducto)
                    || productos[i.IdProducto].Stock < i.Cantidad);

                if (faltante != null)
                {
                    pago.Estado = "PAGADO";
                    pago.EstadoDetalle = "PAGO_APROBADO_SIN_STOCK";
                    pago.FechaActualizacion = DateTime.Now;

                    await _context.SaveChangesAsync();
                    await transaccion.CommitAsync();

                    return pago;
                }

                var venta = new Venta
                {
                    Fecha = DateTime.Now,
                    IdCliente = pago.IdCliente,
                    Total = items.Sum(i => i.Subtotal)
                };

                foreach (var item in items)
                {
                    var producto = productos[item.IdProducto];

                    venta.Detalleventa.Add(new Detalleventa
                    {
                        IdProducto = item.IdProducto,
                        Cantidad = item.Cantidad,
                        PrecioVenta = item.PrecioUnitario,
                        Subtotal = item.Subtotal
                    });

                    producto.Stock -= item.Cantidad;
                }

                _context.Venta.Add(venta);
                await _context.SaveChangesAsync();

                if (string.Equals(pago.Origen, "CARRITO",
                    StringComparison.OrdinalIgnoreCase))
                {
                    var carrito = await _context.Carrito
                        .Include(c => c.Detallecarrito)
                        .FirstOrDefaultAsync(c => c.IdCliente == pago.IdCliente);

                    if (carrito != null)
                    {
                        var detalles = carrito.Detallecarrito
                            .Where(d => idsProductos.Contains(d.IdProducto))
                            .ToList();

                        _context.Detallecarrito.RemoveRange(detalles);
                    }
                }

                pago.IdVenta = venta.IdVenta;
                pago.Estado = "PAGADO";
                pago.FechaActualizacion = DateTime.Now;

                await _context.SaveChangesAsync();
                await transaccion.CommitAsync();

                return pago;
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }
        }

        public static PagoResponseDTO Mapear(Pago pago)
        {
            return new PagoResponseDTO
            {
                IdPago = pago.IdPago,
                IdCliente = pago.IdCliente,
                IdVenta = pago.IdVenta,
                Origen = pago.Origen,
                MercadoPagoOrderId = pago.MercadoPagoOrderId,
                Monto = pago.Monto,
                Moneda = pago.Moneda,
                Estado = pago.Estado,
                EstadoMercadoPago = pago.EstadoMercadoPago,
                EstadoDetalle = pago.EstadoDetalle,
                FechaCreacion = pago.FechaCreacion,
                FechaActualizacion = pago.FechaActualizacion
            };
        }

        private static List<PagoItemSnapshotDTO> DeserializarItems(
            string? itemsJson)
        {
            if (string.IsNullOrWhiteSpace(itemsJson))
                return new List<PagoItemSnapshotDTO>();

            return JsonSerializer.Deserialize<List<PagoItemSnapshotDTO>>(
                itemsJson,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<PagoItemSnapshotDTO>();
        }
    }
}
