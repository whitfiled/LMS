/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using System.Net;
using System.Net.Http.Json;
using Contracts.Accounts;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using WebUI.Services.Accounts;
using WebUI.Shared.Accounts;
using Xunit;

namespace Api.Tests;

public sealed class AccountsTrayTests
{
    [Fact]
    public async Task Tray_displays_account_links_and_encodes_account_names()
    {
        var handler = new TestHandler(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(new AccountDirectoryPage([new AccountSummary(7, "School <North>")], null))
        });

        var client = new AccountDirectoryClient(new HttpClient(handler) { BaseAddress = new Uri("https://localhost/") });
        using var services = new ServiceCollection().AddLogging().AddSingleton(client).BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());

        var html = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var component = await renderer.RenderComponentAsync<AccountsTray>();
            return component.ToHtmlString();
        });

        Assert.Contains("href=\"/accounts\"", html);
        Assert.Contains("href=\"/accounts/7\"", html);
        Assert.Contains("School &lt;North&gt;", html);
    }

    private sealed class TestHandler(HttpResponseMessage response) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => Task.FromResult(response);
    }
}
