using System.Text.Json.Serialization;

namespace Lms.UI.Themes.Models;

public sealed class BrandingVariable
{
    [JsonPropertyName("variable_name")]
    public required string Name { get; init; }

    [JsonPropertyName("type")]
    public required string Type { get; init; }

    [JsonPropertyName("default")]
    public required string DefaultValue { get; init; }

    [JsonPropertyName("accept")]
    public string? AcceptedFileTypes { get; init; }
}