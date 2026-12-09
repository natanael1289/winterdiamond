
using Microsoft.AspNetCore.Components.Forms;
using System.Net.Http.Json;
using VeterinariaWeb.Models.Producto;

namespace VeterinariaWeb.Services;

public class ProductoService
{
    private readonly AuthenticatedApiClient _api;

    public ProductoService(AuthenticatedApiClient api)
    {
        _api = api;
    }

    // ADMINISTRACIÓN

    public async Task<List<ProductoResponseDTO>> GetAll()
    {
        return await _api.GetFromJsonAsync<List<ProductoResponseDTO>>(
            "api/Producto") ?? new List<ProductoResponseDTO>();
    }

    public async Task<ProductoResponseDTO?> GetById(int id)
    {
        return await _api.GetFromJsonAsync<ProductoResponseDTO>(
            $"api/Producto/{id}");
    }

    public async Task<List<ProductoInventarioDTO>> GetInventario()
    {
        return await _api.GetFromJsonAsync<List<ProductoInventarioDTO>>(
            "api/Producto/inventario") ?? new List<ProductoInventarioDTO>();
    }

    // CATÁLOGO PÚBLICO

    public async Task<List<ProductoCatalogoDTO>> GetAllPublico()
    {
        return await _api.GetFromJsonAsync<List<ProductoCatalogoDTO>>(
            "api/Producto/publico") ?? new List<ProductoCatalogoDTO>();
    }

    public async Task<ProductoCatalogoDTO?> GetByIdPublico(int id)
    {
        return await _api.GetFromJsonAsync<ProductoCatalogoDTO>(
            $"api/Producto/publico/{id}");
    }

    // CREAR

    public async Task<ProductoResponseDTO?> Create(ProductoCreateDTO dto)
    {
        var response = await _api.PostAsJsonAsync(
            "api/Producto", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<ProductoResponseDTO>();
    }

    // ACTUALIZAR

    public async Task<ProductoResponseDTO?> Update(
        int id, ProductoUpdateDTO dto)
    {
        var response = await _api.PutAsJsonAsync(
            $"api/Producto/{id}", dto);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return await response.Content.ReadFromJsonAsync<ProductoResponseDTO>();
    }

    // ELIMINAR

    public async Task Delete(int id)
    {
        var response = await _api.DeleteAsync(
            $"api/Producto/{id}");

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
    }

    public async Task SubirImagen(int id, IBrowserFile archivo)
    {
        using var contenido = new MultipartFormDataContent();

        using var stream = archivo.OpenReadStream(5 * 1024 * 1024);
        using var archivoContenido = new StreamContent(stream);

        archivoContenido.Headers.ContentType =
            new System.Net.Http.Headers.MediaTypeHeaderValue(archivo.ContentType);

        contenido.Add(archivoContenido, "file", archivo.Name);

        var response = await _api.PostAsync(
            $"api/Producto/{id}/imagen",
            contenido
        );

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
    }
}
