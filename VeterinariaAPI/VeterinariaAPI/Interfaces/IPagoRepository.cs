using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Text.Json;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs.Pago;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Interfaces;

public interface IPagoRepository
{
    Task<CarritoPagoSnapshotDTO?> ObtenerCarritoSnapshotAsync(
            int idCliente);
    Task<CarritoPagoSnapshotDTO?> ObtenerCompraDirectaSnapshotAsync(
                int idCliente,
                int idProducto,
                int cantidad);
    Task CrearAsync(Pago pago);
    Task GuardarAsync(Pago pago);
    Task<Pago?> GetByIdAsync(int id);
    Task<Pago?> GetByOrderIdAsync(string orderId);
    Task<Pago?> GetByReferenciaAsync(string referencia);
    Task<List<Pago>> GetByClienteAsync(int idCliente);
    Task<List<Pago>> GetAllAsync();
    Task<Pago> AprobarPagoAsync(
            Pago pago,
            string? estadoMercadoPago,
            string? estadoDetalle);
}
