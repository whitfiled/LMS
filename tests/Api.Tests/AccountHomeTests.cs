/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using System.Net;
using System.Net.Http.Json;
using Contracts.Accounts;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using WebUI.Pages.Accounts;
using WebUI.Services.Accounts;
using Xunit;

namespace Api.Tests;

public sealed class AccountHomeTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Course_navigation_is_rendered_only_for_authorized_users(bool allowed)
    {
        var client = new AccountDirectoryClient(new HttpClient(new TestHandler(allowed)) { BaseAddress = new Uri("https://localhost/") });
        using var services = new ServiceCollection().AddLogging().AddSingleton(client)
            .AddSingleton<NavigationManager>(new TestNavigationManager())
            .BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());

        var html = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var parameters = ParameterView.FromDictionary(new Dictionary<string, object?> { [nameof(Show.AccountId)] = 7L });
            var component = await renderer.RenderComponentAsync<Show>(parameters);
            return component.ToHtmlString();
        });

        Assert.Contains("School", html);

        if (allowed)
        {
            Assert.Contains("aria-label=\"Account navigation\"", html);
            Assert.Contains("Course A", html);
            Assert.Contains("C1", html);
        }
        else
        {
            Assert.DoesNotContain("id=\"account-navigation\"", html);
            Assert.DoesNotContain("Course A", html);
            Assert.Contains("do not have permission", html);
        }
    }

    private sealed class TestNavigationManager : NavigationManager
    {
        public TestNavigationManager() => Initialize("https://localhost/", "https://localhost/accounts/7");

        protected override void NavigateToCore(string uri, bool forceLoad) => throw new NotSupportedException();
    }

    private sealed class TestHandler(bool allowed) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.RequestUri!.AbsolutePath.EndsWith("/courses", StringComparison.Ordinal))
            {
                return Task.FromResult(allowed
                    ? new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(new AccountCoursePage([new(1, "Course A", "C1")], null)) }
                    : new HttpResponseMessage(HttpStatusCode.Forbidden));
            }

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(new AccountSummary(7, "School")) });
        }
    }
}
