namespace Domain.Accessibility.Rules;

public static class TableCaptionRuleHelper
{
    public static bool IsEmpty(string? value) => string.IsNullOrWhiteSpace(value);
    public static string Normalize(string? value) => (value ?? "").Trim();
}

