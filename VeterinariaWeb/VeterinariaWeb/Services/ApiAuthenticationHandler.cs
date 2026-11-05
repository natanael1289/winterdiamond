using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Headers;

namespace VeterinariaWeb.Services;

public sealed class ApiAuthenticationHandler(
    AuthenticationStateProvider authenticationStateProvider) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var authenticationState =
            await authenticationStateProvider.GetAuthenticationStateAsync();

        var token = authenticationState.User.FindFirst("access_token")?.Value;

        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
