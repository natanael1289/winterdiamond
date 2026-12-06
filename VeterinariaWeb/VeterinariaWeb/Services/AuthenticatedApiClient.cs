using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Headers;

namespace VeterinariaWeb.Services;

public sealed class AuthenticatedApiClient
{
    private readonly HttpClient _http;
    private readonly AuthenticationStateProvider _authenticationStateProvider;

    public AuthenticatedApiClient(
        HttpClient http,
        AuthenticationStateProvider authenticationStateProvider)
    {
        _http = http;
        _authenticationStateProvider = authenticationStateProvider;
    }

    public async Task<T?> GetFromJsonAsync<T>(string requestUri)
    {
        using var response = await SendAsync(HttpMethod.Get, requestUri);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<T>();
    }
    public Task<HttpResponseMessage> GetAsync(string requestUri)
    {
        return SendAsync(HttpMethod.Get, requestUri);
    }

    public Task<HttpResponseMessage> PostAsJsonAsync<T>(
        string requestUri,
        T value)
    {
        return SendAsync(HttpMethod.Post, requestUri, value);
    }

    public Task<HttpResponseMessage> PostAsync(
    string requestUri,
    HttpContent content)
    {
        return SendAsync(HttpMethod.Post, requestUri, content);
    }

    public Task<HttpResponseMessage> PutAsJsonAsync<T>(
        string requestUri,
        T value)
    {
        return SendAsync(HttpMethod.Put, requestUri, value);
    }

    public Task<HttpResponseMessage> PutAsync(string requestUri)
    {
        return SendAsync(HttpMethod.Put, requestUri);
    }

    public Task<HttpResponseMessage> DeleteAsync(string requestUri)
    {
        return SendAsync(HttpMethod.Delete, requestUri);
    }

    private async Task<HttpResponseMessage> SendAsync<T>(
        HttpMethod method,
        string requestUri,
        T? value = default)
    {
        var authenticationState =
            await _authenticationStateProvider.GetAuthenticationStateAsync();

        using var request = new HttpRequestMessage(method, requestUri);
        var token = authenticationState.User.FindFirst("access_token")?.Value;

        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        if (value is not null)
        {
            request.Content = JsonContent.Create(value);
        }

        return await _http.SendAsync(request);
    }

    private async Task<HttpResponseMessage> SendAsync(
    HttpMethod method,
    string requestUri,
    HttpContent content)
    {
        var authenticationState =
            await _authenticationStateProvider.GetAuthenticationStateAsync();

        using var request = new HttpRequestMessage(method, requestUri);

        var token = authenticationState.User.FindFirst("access_token")?.Value;

        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        request.Content = content;

        return await _http.SendAsync(request);
    }

    private Task<HttpResponseMessage> SendAsync(
        HttpMethod method,
        string requestUri)
    {
        return SendAsync<object?>(method, requestUri);
    }
}
