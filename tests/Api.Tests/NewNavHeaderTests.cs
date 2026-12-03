/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using WebUI.Shared;
using Xunit;

namespace Api.Tests;

public sealed class NewNavHeaderTests
{
    [Fact]
    public async Task Header_combines_mobile_and_side_navigation_with_saved_state()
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
                [nameof(NewNavHeader.DisplayName)] = "James Grant",
                [nameof(NewNavHeader.PageTitle)] = "Dashboard",
                [nameof(NewNavHeader.IsMinimized)] = true,
                [nameof(NewNavHeader.CanChangePreference)] = false
            };

            var component = await renderer.RenderComponentAsync<NewNavHeader>(ParameterView.FromDictionary(parameters));
            return component.ToHtmlString();
        });

        Assert.Contains("global-navigation-shell--minimized", html);
        Assert.Contains("global-navigation__mobile-header", html);
        Assert.Contains("aria-expanded=\"false\"", html);
        Assert.Contains("aria-controls=\"global-navigation\"", html);
        Assert.Contains("aria-label=\"Expand Navigation\"", html);
        Assert.Contains("disabled", html);
        Assert.Contains("JG", html);
    }

    private sealed class TestNavigationManager : NavigationManager
    {
        public TestNavigationManager() => Initialize("https://localhost/", "https://localhost/");

        protected override void NavigateToCore(string uri, bool forceLoad) => throw new NotSupportedException();
    }

    private sealed class TestJavaScript : IJSRuntime
    {
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) => throw new NotSupportedException();

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args) => throw new NotSupportedException();
    }
}
