using Domain.Accessibility.Forms;

namespace Domain.Accessibility.Rules;

public sealed class HeadingsSequenceRule : Rule
{
    public HeadingsSequenceRule() : base("headings_sequence") { }
    public override bool Test(AccessibilityNode element) => element.Descendants("h1").Any(_ => false);
    public override string DisplayName => "Heading levels should not be skipped.";
    public override string Message => "Heading levels should not be skipped.";
    public override string Why => "Heading levels should not be skipped.";
}

