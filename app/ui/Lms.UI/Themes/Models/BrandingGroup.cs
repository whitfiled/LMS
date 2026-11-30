using System.Text.Json.Serialization;

namespace Lms.UI.Themes.Models;

public sealed class BrandingGroup
{
    [JsonPropertyName("group_key")]
    public required string GroupKey { get; init; }

    [JsonPropertyName("variables")]
    public required List<BrandingVariable> Variables { get; init; }
}