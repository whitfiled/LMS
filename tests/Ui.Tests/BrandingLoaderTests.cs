/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using System.Net;
using Lms.UI.Themes;
using Xunit;

namespace Ui.Tests;

public sealed class BrandingLoaderTests
{
    [Fact]
    public async Task Loads_the_existing_themes_asset_and_resolves_its_values()
    {
        var handler = new BrandingHandler();
        using var client = new HttpClient(handler) { BaseAddress = new Uri("https://localhost/") };

        var catalog = await BrandingLoader.LoadAsync(client);

        Assert.Equal("/_content/Lms.UI/styles/themes/branding.json", handler.Path);
        Assert.Equal("#abcdef", BrandingColors.Resolve(catalog)["link-color"]);
    }

    private sealed class BrandingHandler : HttpMessageHandler
    {
        public string? Path { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Path = request.RequestUri?.AbsolutePath;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""
                    [{"group_key":"global","variables":[
                      {"variable_name":"primary-color","type":"color","default":"#abcdef"},
                      {"variable_name":"link-color","type":"color","default":"$primary-color"}
                    ]}]
                    """, System.Text.Encoding.UTF8, "application/json")
            });
        }
    }
}
