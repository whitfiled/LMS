namespace Domain.Accessibility.Issue.ContentChecker;

public sealed partial class HtmlChecker
{
    public IReadOnlyList<AccessibilityIssue> Check(string html, IEnumerable<Rule> rules) => Domain.Accessibility.Issue.ContentCheckService.Check(rules, new AccessibilityNode(AccessibilityDocument.Parse(html).Root!));
}

