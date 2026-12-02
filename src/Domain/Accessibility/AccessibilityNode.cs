using System.Xml.Linq;

namespace Domain.Accessibility;

public sealed class AccessibilityNode
{
    public AccessibilityNode(XElement element) => Element = element;
    public XElement Element { get; }
    public string Name => Element.Name.LocalName;
    public string Text => Element.Value;
    public string? Attribute(string name) => Element.Attribute(name)?.Value;
    public IEnumerable<AccessibilityNode> Children => Element.Elements().Select(x => new AccessibilityNode(x));
    public IEnumerable<AccessibilityNode> Descendants(string name) => Element.Descendants(name).Select(x => new AccessibilityNode(x));
    public override string ToString() => Element.ToString(SaveOptions.DisableFormatting);
}
