/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using System.Net.Http.Json;
using Contracts.Preferences;
using Microsoft.AspNetCore.Components.WebAssembly.Http;
using WebUI.Services.Authentication;

namespace WebUI.Services.Preferences;

public sealed class NavigationPreferenceClient(HttpClient client, SessionClient session)
{
    public async Task<bool> GetCollapsedAsync(CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest(HttpMethod.Get);
        using var response = await client.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return (await SessionClient.ReadRequiredJsonAsync<NavigationPreferenceResponse>(response, cancellationToken)).CollapseGlobalNav;
    }

    public async Task<bool> SetCollapsedAsync(bool collapsed, CancellationToken cancellationToken = default)
    {
        var token = await session.GetAntiforgeryTokenAsync(cancellationToken);
        using var request = CreateRequest(HttpMethod.Put);
        request.Headers.Add("X-LMS-CSRF", token);
        request.Content = JsonContent.Create(new UpdateNavigationPreferenceRequest(collapsed));
        using var response = await client.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return (await SessionClient.ReadRequiredJsonAsync<NavigationPreferenceResponse>(response, cancellationToken)).CollapseGlobalNav;
    }

    private static HttpRequestMessage CreateRequest(HttpMethod method)
    {
        var request = new HttpRequestMessage(method, "api/users/me/navigation-preference");
        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
        return request;
    }
}
