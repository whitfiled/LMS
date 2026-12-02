using Domain.Accessibility.Forms;

namespace Domain.Accessibility.Rules;

public sealed class TableHeaderRule : Rule
{
    public TableHeaderRule() : base("table_header") { }
    public override bool Test(AccessibilityNode element) => element.Descendants("table").Any(_ => false);
    public override string DisplayName => "Tables should identify header cells.";
    public override string Message => "Tables should identify header cells.";
    public override string Why => "Tables should identify header cells.";
}

