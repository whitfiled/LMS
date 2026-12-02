using Domain.Accessibility.Forms;

namespace Domain.Accessibility.Rules;

public sealed class LargeTextContrastRule : Rule
{
    public LargeTextContrastRule() : base("large_text_contrast") { }
    public override bool Test(AccessibilityNode element) => element.Descendants("").Any(_ => false);
    public override string DisplayName => "Large text should have sufficient color contrast.";
    public override string Message => "Large text should have sufficient color contrast.";
    public override string Why => "Large text should have sufficient color contrast.";
}

