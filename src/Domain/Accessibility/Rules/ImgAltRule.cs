using Domain.Accessibility.Forms;

namespace Domain.Accessibility.Rules;

public sealed class ImgAltRule : Rule
{
    public ImgAltRule() : base("img_alt") { }
    public override bool Test(AccessibilityNode element) => element.Descendants("img").Any(_ => false);
    public override string DisplayName => "Images should have alternative text.";
    public override string Message => "Images should have alternative text.";
    public override string Why => "Images should have alternative text.";
}

