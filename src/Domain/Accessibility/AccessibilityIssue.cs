namespace Domain.Accessibility;

public sealed record AccessibilityIssue(
    string RuleId,
    string Message,
    string Why,
    string ResourceType = "",
    string ResourceId = "",
    string Path = "",
    string Severity = "error",
    FormField? Form = null);
