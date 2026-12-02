namespace Domain.Accessibility;

public sealed class AccessibilityIssueModel
{
    public required string RuleId { get; init; }
    public required string Message { get; init; }
    public string Why { get; init; } = "";
    public string Path { get; init; } = "";
    public string Severity { get; init; } = "error";
}

