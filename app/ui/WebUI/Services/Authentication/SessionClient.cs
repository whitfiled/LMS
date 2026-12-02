/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Contracts.Authentication;
using Microsoft.AspNetCore.Components.WebAssembly.Http;

namespace WebUI.Services.Authentication;

public sealed class SessionClient(HttpClient client)
{
    public async Task<SessionResponse?> CurrentAsync(CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest(HttpMethod.Get, "api/session");
        using var response = await client.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
            return null;

        response.EnsureSuccessStatusCode();
        return await ReadRequiredJsonAsync<SessionResponse>(response, cancellationToken);
    }

    public async Task<bool> SignInAsync(SignInRequest input, CancellationToken cancellationToken = default)
    {
        var token = await GetAntiforgeryTokenAsync(cancellationToken);
        using var request = CreateRequest(HttpMethod.Post, "api/session/login");
        request.Headers.Add("X-LMS-CSRF", token);
        request.Content = JsonContent.Create(input);
        using var response = await client.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
            return false;

        response.EnsureSuccessStatusCode();
        return true;
    }

    public async Task SignOutAsync(CancellationToken cancellationToken = default)
    {
        var token = await GetAntiforgeryTokenAsync(cancellationToken);
        using var request = CreateRequest(HttpMethod.Post, "api/session/logout");
        request.Headers.Add("X-LMS-CSRF", token);
        using var response = await client.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task<string> GetAntiforgeryTokenAsync(CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest(HttpMethod.Get, "api/session/antiforgery");
        using var response = await client.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
        var token = await ReadRequiredJsonAsync<AntiforgeryResponse>(response, cancellationToken);

        if (string.IsNullOrWhiteSpace(token.RequestToken))
            throw new HttpRequestException("The server did not return an antiforgery token.");

        return token.RequestToken;
    }

    internal static async Task<T> ReadRequiredJsonAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var mediaType = response.Content.Headers.ContentType?.MediaType;

        if (!string.Equals(mediaType, "application/json", StringComparison.OrdinalIgnoreCase) &&
            !(mediaType?.EndsWith("+json", StringComparison.OrdinalIgnoreCase) ?? false))
            throw new HttpRequestException("The server returned an unexpected response format.");

        try
        {
            return await response.Content.ReadFromJsonAsync<T>(cancellationToken)
                ?? throw new HttpRequestException("The server returned an empty response.");
        }
        catch (JsonException exception)
        {
            throw new HttpRequestException("The server returned an invalid response.", exception);
        }
    }

    private static HttpRequestMessage CreateRequest(HttpMethod method, string path)
    {
        var request = new HttpRequestMessage(method, path);
        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
        return request;
    }
}
