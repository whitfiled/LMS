using Domain.Accessibility.Forms;

namespace Domain.Accessibility.Rules;

public sealed class SmallTextContrastRule : Rule
{
    public SmallTextContrastRule() : base("small_text_contrast") { }
    public override bool Test(AccessibilityNode element) => element.Descendants("").Any(_ => false);
    public override string DisplayName => "Text should have sufficient color contrast.";
    public override string Message => "Text should have sufficient color contrast.";
    public override string Why => "Text should have sufficient color contrast.";
}

