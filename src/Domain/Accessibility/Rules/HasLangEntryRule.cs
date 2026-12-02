using Domain.Accessibility.Forms;

namespace Domain.Accessibility.Rules;

public sealed class HasLangEntryRule : Rule
{
    public HasLangEntryRule() : base("has_lang_entry") { }
    public override bool Test(AccessibilityNode element) => element.Descendants("").Any(_ => false);
    public override string DisplayName => "The document should declare a language.";
    public override string Message => "The document should declare a language.";
    public override string Why => "The document should declare a language.";
}

