using Domain.Accessibility.Forms;

namespace Domain.Accessibility.Rules;

public sealed class TableCaptionRule : Rule
{
    public TableCaptionRule() : base("table_caption") { }
    public override bool Test(AccessibilityNode element) => element.Descendants("table").Any(_ => false);
    public override string DisplayName => "Tables should have a caption.";
    public override string Message => "Tables should have a caption.";
    public override string Why => "Tables should have a caption.";
}

