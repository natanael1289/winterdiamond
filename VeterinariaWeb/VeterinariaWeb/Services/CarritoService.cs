
using System.Net.Http.Json;
using VeterinariaWeb.Models.Carrito;

namespace VeterinariaWeb.Services;

public class CarritoService
{
    private readonly AuthenticatedApiClient _api;

    // Se dispara cuando el carrito del cliente cambia (agregar, actualizar o quitar),
    // para que el badge del header se actualice sin recargar la página.
    public event Action? CarritoCambio;

    public CarritoService(AuthenticatedApiClient api)
    {
        _api = api;
    }

    public async Task<CarritoResponseDTO?> GetMiCarrito()
    {
        return await _api.GetFromJsonAsync<CarritoResponseDTO>(
            "api/Carrito/mio");
    }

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

        CarritoCambio?.Invoke();

        return await response.Content
            .ReadFromJsonAsync<DetalleCarritoResponseDTO>();
    }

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

        CarritoCambio?.Invoke();

        return await response.Content
            .ReadFromJsonAsync<DetalleCarritoResponseDTO>();
    }

    public async Task EliminarProducto(int idProducto)
    {
        var response = await _api.DeleteAsync(
            $"api/Carrito/mio/productos/{idProducto}");

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        CarritoCambio?.Invoke();
    }
}
