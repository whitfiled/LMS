/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Lms.UI.Navigation;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using Xunit;

namespace Ui.Tests;

public sealed class GlobalNavigationTests
{
    [Fact]
    public async Task Renders_dashboard_and_account_with_unavailable_items_disabled()
    {
        using var services = new ServiceCollection().AddLogging().AddSingleton<NavigationManager>(new TestNavigationManager()).AddSingleton<IJSRuntime, TestJavaScript>().BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());

        var html = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var component = await renderer.RenderComponentAsync<GlobalNavigation>(ParameterView.FromDictionary(
                new Dictionary<string, object?> { [nameof(GlobalNavigation.DisplayName)] = "James Grant" }));
            return component.ToHtmlString();
        });

        Assert.Contains("Global Navigation", html);
        Assert.Contains("Skip To Content", html);
        Assert.Contains("JG", html);
        Assert.Contains("Dashboard", html);
        Assert.Contains("href=\"/\"", html);
        Assert.Contains("https://localhost/_content/Lms.UI/images/icons/navigation/dashboard.svg", html);
        Assert.Contains("https://localhost/_content/Lms.UI/images/icons/navigation/hamburger.svg", html);
        Assert.Contains("Courses (not available yet)", html);
        Assert.Contains("Calendar (not available yet)", html);
        Assert.Contains("aria-disabled=\"true\"", html);
        Assert.DoesNotContain("href=\"/courses\"", html);
    }

    [Fact]
    public async Task Icon_urls_respect_the_application_base_path()
    {
        using var services = new ServiceCollection().AddLogging()
            .AddSingleton<NavigationManager>(new TestNavigationManager("https://localhost/lms/"))
            .AddSingleton<IJSRuntime, TestJavaScript>()
            .BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());

        var html = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var component = await renderer.RenderComponentAsync<GlobalNavigation>(ParameterView.FromDictionary(
                new Dictionary<string, object?> { [nameof(GlobalNavigation.DisplayName)] = "James Grant" }));
            return component.ToHtmlString();
        });

        Assert.Contains("https://localhost/lms/_content/Lms.UI/images/icons/navigation/dashboard.svg", html);
        Assert.Contains("https://localhost/lms/_content/Lms.UI/images/icons/navigation/arrow-open-left.svg", html);
    }

    private sealed class TestNavigationManager : NavigationManager
    {
        public TestNavigationManager(string baseUri = "https://localhost/") => Initialize(baseUri, baseUri);
        protected override void NavigateToCore(string uri, bool forceLoad) => throw new NotSupportedException();
    }

    private sealed class TestJavaScript : IJSRuntime
    {
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) => throw new NotSupportedException();

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args) => throw new NotSupportedException();
    }
}
