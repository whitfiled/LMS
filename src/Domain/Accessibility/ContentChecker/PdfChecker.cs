namespace Domain.Accessibility.Issue.ContentChecker;

public sealed partial class PdfChecker
{
    public IReadOnlyList<AccessibilityIssue> Check(string text) => Array.Empty<AccessibilityIssue>();
}

