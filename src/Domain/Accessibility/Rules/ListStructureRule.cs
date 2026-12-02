using Domain.Accessibility.Forms;

namespace Domain.Accessibility.Rules;

public sealed class ListStructureRule : Rule
{
    public ListStructureRule() : base("list_structure") { }
    public override bool Test(AccessibilityNode element) => element.Descendants("").Any(_ => false);
    public override string DisplayName => "List content should use valid list structure.";
    public override string Message => "List content should use valid list structure.";
    public override string Why => "List content should use valid list structure.";
}

