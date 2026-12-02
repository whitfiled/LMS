using Domain.Accessibility.Forms;

namespace Domain.Accessibility.Rules;

public sealed class AdjacentLinksRule : Rule
{
    public AdjacentLinksRule() : base("adjacent_links") { }
    public override bool Test(AccessibilityNode element) => element.Descendants("").Any(_ => false);
    public override string DisplayName => "Adjacent links should be separated by meaningful content.";
    public override string Message => "Adjacent links should be separated by meaningful content.";
    public override string Why => "Adjacent links should be separated by meaningful content.";
}

