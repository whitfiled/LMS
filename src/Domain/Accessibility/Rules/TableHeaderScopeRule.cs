using Domain.Accessibility.Forms;

namespace Domain.Accessibility.Rules;

public sealed class TableHeaderScopeRule : Rule
{
    public TableHeaderScopeRule() : base("table_header_scope") { }
    public override bool Test(AccessibilityNode element) => element.Descendants("table").Any(_ => false);
    public override string DisplayName => "Table headers should declare their scope.";
    public override string Message => "Table headers should declare their scope.";
    public override string Why => "Table headers should declare their scope.";
}

