using Domain.Accessibility.Forms;

namespace Domain.Accessibility.Rules;

public sealed class ImgAltLengthRule : Rule
{
    public ImgAltLengthRule() : base("img_alt_length") { }
    public override bool Test(AccessibilityNode element) => element.Descendants("img").Any(_ => false);
    public override string DisplayName => "Image alternative text should be concise.";
    public override string Message => "Image alternative text should be concise.";
    public override string Why => "Image alternative text should be concise.";
}

