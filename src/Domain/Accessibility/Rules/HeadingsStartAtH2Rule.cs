using Domain.Accessibility.Forms;

namespace Domain.Accessibility.Rules;

public sealed class HeadingsStartAtH2Rule : Rule
{
    public HeadingsStartAtH2Rule() : base("headings_start_at_h2") { }
    public override bool Test(AccessibilityNode element) => element.Descendants("h1").Any(_ => false);
    public override string DisplayName => "Headings should start at level two.";
    public override string Message => "Headings should start at level two.";
    public override string Why => "Headings should start at level two.";
}

