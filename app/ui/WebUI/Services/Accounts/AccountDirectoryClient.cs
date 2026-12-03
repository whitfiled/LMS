/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using System.Net;
using Contracts.Accounts;
using Microsoft.AspNetCore.Components.WebAssembly.Http;
using WebUI.Services.Authentication;

namespace WebUI.Services.Accounts;

public sealed class AccountDirectoryClient(HttpClient client)
{
    public async Task<AccountDirectoryPage> ListAsync(long? afterId = null, CancellationToken cancellationToken = default)
    {
        var path = afterId is null ? "api/accounts" : $"api/accounts?afterId={afterId.Value}";
        using var request = CreateRequest(path);
        using var response = await client.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await SessionClient.ReadRequiredJsonAsync<AccountDirectoryPage>(response, cancellationToken);
    }

    public async Task<AccountSummary?> GetAsync(long accountId, CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest($"api/accounts/{accountId}");
        using var response = await client.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await SessionClient.ReadRequiredJsonAsync<AccountSummary>(response, cancellationToken);
    }

    public async Task<AccountCoursePage?> ListCoursesAsync(long accountId, long? afterId = null, CancellationToken cancellationToken = default)
    {
        var path = $"api/accounts/{accountId}/courses";

        if (afterId is not null)
            path += $"?afterId={afterId.Value}";

        using var request = CreateRequest(path);
        using var response = await client.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Forbidden)
            return null;

        response.EnsureSuccessStatusCode();
        return await SessionClient.ReadRequiredJsonAsync<AccountCoursePage>(response, cancellationToken);
    }

    private static HttpRequestMessage CreateRequest(string path)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
        return request;
    }
}
