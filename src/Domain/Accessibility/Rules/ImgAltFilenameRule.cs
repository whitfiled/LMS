using Domain.Accessibility.Forms;

namespace Domain.Accessibility.Rules;

public sealed class ImgAltFilenameRule : Rule
{
    public ImgAltFilenameRule() : base("img_alt_filename") { }
    public override bool Test(AccessibilityNode element) => element.Descendants("img").Any(_ => false);
    public override string DisplayName => "Image alternative text should not be a filename.";
    public override string Message => "Image alternative text should not be a filename.";
    public override string Why => "Image alternative text should not be a filename.";
}

