/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using System.Net;
using System.Net.Http.Json;
using Contracts.Accounts;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using AccountsIndex = WebUI.Pages.Accounts.Index;
using WebUI.Services.Accounts;
using Xunit;

namespace Api.Tests;

public sealed class AccountsIndexTests
{
    [Fact]
    public async Task Account_table_displays_real_names_and_marks_unavailable_columns()
    {
        var client = new AccountDirectoryClient(new HttpClient(new TestHandler()) { BaseAddress = new Uri("https://localhost/") });
        using var services = new ServiceCollection().AddLogging().AddSingleton(client).BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());

        var html = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var component = await renderer.RenderComponentAsync<AccountsIndex>();
            return component.ToHtmlString();
        });

        Assert.Contains("<table", html);
        Assert.Contains("Subaccounts", html);
        Assert.Contains("Courses", html);
        Assert.Contains("Settings", html);
        Assert.Contains("href=\"/accounts/7\"", html);
        Assert.Contains("aria-label=\"Not available\"", html);
    }

    private sealed class TestHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(new AccountDirectoryPage([new AccountSummary(7, "School")], null))
            });
    }
}
