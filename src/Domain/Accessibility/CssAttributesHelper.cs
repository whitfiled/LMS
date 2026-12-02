using System.Globalization;
using System.Text.RegularExpressions;

namespace Domain.Accessibility;

public static class CssAttributesHelper
{
    public static IReadOnlyDictionary<string,string> ParseInlineStyles(string? style) =>
        (style ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Split(':',2))
        .Where(x => x.Length == 2).ToDictionary(x => x[0].Trim().ToLowerInvariant(), x => x[1].Trim(), StringComparer.OrdinalIgnoreCase);
    public static double? ExtractFontSize(string? style) => ParsePixels(ParseInlineStyles(style).GetValueOrDefault("font-size"));
    public static int? ExtractFontWeight(string? style) => int.TryParse(ParseInlineStyles(style).GetValueOrDefault("font-weight"), out var n) ? n : null;
    public static string? ExtractColor(string? style, string property) => ParseInlineStyles(style).GetValueOrDefault(property);
    public static string ExtractBackgroundColor(string? style, string @default = "#FFFFFF") => ParseInlineStyles(style).GetValueOrDefault("background-color") ?? @default;
    private static double? ParsePixels(string? value) => value is not null && double.TryParse(Regex.Match(value, @"[-+]?\d+(\.\d+)?").Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var n) ? n : null;
}

