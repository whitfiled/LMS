namespace Domain.Accessibility.Issue;

public static class ContentCheckService
{
    public static IReadOnlyList<AccessibilityIssue> Check(IEnumerable<Rule> rules, AccessibilityNode element) => rules.Where(rule => rule.Test(element)).Select(rule => new AccessibilityIssue(rule.Id, rule.Message, rule.Why, Form: rule.Form(element))).ToArray();
}

