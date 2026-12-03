/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Lms.UI.Features.NavigationHeader;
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
    public async Task Renders_canvas_navigation_links_and_tray_buttons()
    {
        using var services = new ServiceCollection().AddLogging().AddSingleton<NavigationManager>(new TestNavigationManager()).AddSingleton<IJSRuntime, TestJavaScript>().BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());

        var html = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var component = await renderer.RenderComponentAsync<SideNav>(ParameterView.FromDictionary(
                new Dictionary<string, object?> { [nameof(SideNav.DisplayName)] = "James Grant" }));
            return component.ToHtmlString();
        });

        Assert.Contains("Global Navigation", html);
        Assert.Contains("Skip To Content", html);
        Assert.Contains("JG", html);
        Assert.Contains("Dashboard", html);
        Assert.Contains("href=\"/\"", html);
        Assert.Contains("https://localhost/_content/Lms.UI/images/icons/navigation/dashboard.svg", html);
        Assert.Contains("href=\"/calendar\"", html);
        Assert.Contains("href=\"/conversations\"", html);
        Assert.Contains("aria-controls=\"global-navigation-tray\"", html);
        Assert.Contains("Courses", html);
        Assert.Contains("History", html);
        Assert.Contains("Help", html);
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
            var component = await renderer.RenderComponentAsync<SideNav>(ParameterView.FromDictionary(
                new Dictionary<string, object?> { [nameof(SideNav.DisplayName)] = "James Grant" }));
            return component.ToHtmlString();
        });

        Assert.Contains("https://localhost/lms/_content/Lms.UI/images/icons/navigation/dashboard.svg", html);
        Assert.Contains("https://localhost/lms/_content/Lms.UI/images/icons/navigation/arrow-open-left.svg", html);
    }

    [Fact]
    public async Task Mobile_navigation_renders_the_supplied_title_and_expanded_state()
    {
        using var services = new ServiceCollection().AddLogging()
            .AddSingleton<NavigationManager>(new TestNavigationManager("https://localhost/lms/"))
            .BuildServiceProvider();

        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());

        var html = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var parameters = new Dictionary<string, object?>
            {
                [nameof(MobileNavigation.PageTitle)] = "Courses",
                [nameof(MobileNavigation.IsMobileOpen)] = true
            };

            var component = await renderer.RenderComponentAsync<MobileNavigation>(ParameterView.FromDictionary(parameters));
            return component.ToHtmlString();
        });

        Assert.Contains("Courses", html);
        Assert.Contains("aria-expanded=\"true\"", html);
        Assert.Contains("aria-controls=\"global-navigation\"", html);
        Assert.Contains("https://localhost/lms/_content/Lms.UI/images/icons/navigation/hamburger.svg", html);
    }

    [Fact]
    public async Task Configured_logo_and_avatar_are_rendered_when_supplied()
    {
        using var services = new ServiceCollection().AddLogging()
            .AddSingleton<NavigationManager>(new TestNavigationManager())
            .AddSingleton<IJSRuntime, TestJavaScript>()
            .BuildServiceProvider();

        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());

        var html = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var parameters = new Dictionary<string, object?>
            {
                [nameof(SideNav.DisplayName)] = "James Grant",
                [nameof(SideNav.LogoUrl)] = "/brand/logo.png",
                [nameof(SideNav.AvatarUrl)] = "/avatar.png"
            };

            var component = await renderer.RenderComponentAsync<SideNav>(ParameterView.FromDictionary(parameters));
            return component.ToHtmlString();
        });

        Assert.Contains("src=\"/brand/logo.png\"", html);
        Assert.Contains("src=\"/avatar.png\"", html);
        Assert.DoesNotContain(">JG<", html);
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
