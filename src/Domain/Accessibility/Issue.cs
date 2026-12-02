namespace Domain.Accessibility;

public sealed class IssueService
{
    public IssueService(object? context = null) => Context = context;
    public object? Context { get; }
    public IReadOnlyList<AccessibilityIssue> Generate(IEnumerable<Rule> rules, string html) => new Issue.ContentChecker.HtmlChecker().Check(html, rules);
}
