/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Lms.UI.Themes;
using Lms.UI.Themes.Models;
using System.Text.Json;
using Xunit;

namespace Ui.Tests;

public sealed class BrandingColorsTests
{
    [Fact]
    public void Existing_branding_file_resolves_all_color_values()
    {
        var json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "branding.json"));
        var groups = JsonSerializer.Deserialize<List<BrandingGroup>>(json);
        Assert.NotNull(groups);

        var colors = BrandingColors.Resolve(new BrandingCatalog(groups));

        Assert.Equal(colors["primary-color"], colors["primary-button-background-color"]);
        Assert.Equal(colors["link-color"], colors["global-navigation-active-item-text-color"]);
        Assert.False(colors.ContainsKey("login-custom-message"));
    }

    [Fact]
    public void Resolves_color_references_from_catalog_without_exporting_images_or_text()
    {
        var catalog = new BrandingCatalog([new BrandingGroup
        {
            GroupKey = "global",
            Variables =
            [
                new BrandingVariable { Name = "primary-color", Type = "color", DefaultValue = "#123456" },
                new BrandingVariable { Name = "primary-button-background-color", Type = "color", DefaultValue = "$primary-color" },
                new BrandingVariable { Name = "login-border", Type = "color", DefaultValue = "none" },
                new BrandingVariable { Name = "logo", Type = "image", DefaultValue = "/logo.svg" },
                new BrandingVariable { Name = "message", Type = "textarea", DefaultValue = "hello" }
            ]
        }]);

        var colors = BrandingColors.Resolve(catalog);

        Assert.Equal("#123456", colors["primary-color"]);
        Assert.Equal("#123456", colors["primary-button-background-color"]);
        Assert.Equal("none", colors["login-border"]);
        Assert.False(colors.ContainsKey("logo"));
        Assert.False(colors.ContainsKey("message"));
    }

    [Fact]
    public void Circular_references_are_rejected()
    {
        var catalog = new BrandingCatalog([new BrandingGroup
        {
            GroupKey = "global",
            Variables =
            [
                new BrandingVariable { Name = "first", Type = "color", DefaultValue = "$second" },
                new BrandingVariable { Name = "second", Type = "color", DefaultValue = "$first" }
            ]
        }]);

        Assert.Throws<InvalidOperationException>(() => BrandingColors.Resolve(catalog));
    }
}
