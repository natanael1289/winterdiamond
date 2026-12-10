using System.Net.Http.Json;
using VeterinariaWeb.Models.Pago;

namespace VeterinariaWeb.Services;

public class PagoService
{
    private readonly AuthenticatedApiClient _api;

    public PagoService(AuthenticatedApiClient api)
    {
        _api = api;
    }

    public async Task<PagoCreacionResponseDTO?> CrearPagoCarrito()
    {
        using var response = await _api.PostAsJsonAsync(
            "api/Pagos/carrito",
            new { });

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(await LeerError(
                response,
                "No se pudo iniciar el pago con Mercado Pago."));
        }

        return await response.Content
            .ReadFromJsonAsync<PagoCreacionResponseDTO>();
    }

    public async Task<PagoCreacionResponseDTO?> CrearPagoDirecto(
        int idProducto, int cantidad)
    {
        using var response = await _api.PostAsJsonAsync(
            "api/Pagos/directo",
            new { idProducto, cantidad });

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(await LeerError(
                response,
                "No se pudo iniciar el pago de la compra directa."));
        }

        return await response.Content
            .ReadFromJsonAsync<PagoCreacionResponseDTO>();
    }

    public async Task<PagoResponseDTO?> SincronizarPorReferencia(
        string referencia)
    {
        using var response = await _api.PostAsJsonAsync(
            $"api/Pagos/referencia/{Uri.EscapeDataString(referencia)}/sincronizar",
            new { });

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(await LeerError(
                response,
                "No se pudo consultar el estado del pago."));
        }

        return await response.Content.ReadFromJsonAsync<PagoResponseDTO>();
    }

    public async Task<PagoResponseDTO?> Sincronizar(int pagoId)
    {
        using var response = await _api.PostAsJsonAsync(
            $"api/Pagos/{pagoId}/sincronizar",
            new { });

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(await LeerError(
                response,
                "No se pudo consultar el estado del pago."));
        }

        return await response.Content.ReadFromJsonAsync<PagoResponseDTO>();
    }

    private static async Task<string> LeerError(
        HttpResponseMessage response,
        string porDefecto)
    {
        var error = await response.Content.ReadAsStringAsync();

        if (string.IsNullOrWhiteSpace(error))
            return porDefecto;

        error = error.Trim();

        if (error.Length >= 2
            && error.StartsWith('"')
            && error.EndsWith('"'))
        {
            error = error[1..^1];
        }

        return error;
    }
}
