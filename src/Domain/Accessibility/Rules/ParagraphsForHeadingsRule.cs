using Domain.Accessibility.Forms;

namespace Domain.Accessibility.Rules;

public sealed class ParagraphsForHeadingsRule : Rule
{
    public ParagraphsForHeadingsRule() : base("paragraphs_for_headings") { }
    public override bool Test(AccessibilityNode element) => element.Descendants("h1").Any(_ => false);
    public override string DisplayName => "Paragraphs should not be used as headings.";
    public override string Message => "Paragraphs should not be used as headings.";
    public override string Why => "Paragraphs should not be used as headings.";
}

