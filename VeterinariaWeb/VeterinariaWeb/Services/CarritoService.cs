
using System.Net.Http.Json;
using VeterinariaWeb.Models.Carrito;

namespace VeterinariaWeb.Services;

public class CarritoService
{
    private readonly AuthenticatedApiClient _api;

    public CarritoService(AuthenticatedApiClient api)
    {
        _api = api;
    }

    // Obtener el carrito del cliente autenticado.
    public async Task<CarritoResponseDTO?> GetMiCarrito()
    {
        return await _api.GetFromJsonAsync<CarritoResponseDTO>(
            "api/Carrito/mio");
    }

    // Agregar un producto al carrito.
    public async Task<DetalleCarritoResponseDTO?> AgregarProducto(
        DetalleCarritoClienteCreateDTO dto)
    {
        var response = await _api.PostAsJsonAsync(
            "api/Carrito/mio/productos", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content
            .ReadFromJsonAsync<DetalleCarritoResponseDTO>();
    }

    // Actualizar la cantidad de un producto.
    public async Task<DetalleCarritoResponseDTO?> ActualizarCantidad(
        int idProducto, DetalleCarritoCantidadDTO dto)
    {
        var response = await _api.PutAsJsonAsync(
            $"api/Carrito/mio/productos/{idProducto}", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content
            .ReadFromJsonAsync<DetalleCarritoResponseDTO>();
    }

    // Eliminar un producto del carrito.
    public async Task EliminarProducto(int idProducto)
    {
        var response = await _api.DeleteAsync(
            $"api/Carrito/mio/productos/{idProducto}");

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
    }
}
