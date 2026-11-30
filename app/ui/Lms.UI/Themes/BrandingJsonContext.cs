using Lms.UI.Themes.Models;
using System.Text.Json.Serialization;

namespace Lms.UI.Themes;

[JsonSerializable(typeof(List<BrandingGroup>),
    TypeInfoPropertyName = "BrandingGroups")]
internal partial class BrandingJsonContext : JsonSerializerContext
{
}