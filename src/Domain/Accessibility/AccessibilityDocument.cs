using System.Xml.Linq;

namespace Domain.Accessibility;

public static class AccessibilityDocument
{
    public static XDocument Parse(string html) => XDocument.Parse($"<root>{html}</root>", LoadOptions.PreserveWhitespace);

    public static AccessibilityNode? AtPath(string html, IEnumerable<int> path)
    {
        AccessibilityNode? current = new(XDocument.Parse($"<root>{html}</root>").Root!);
        foreach (var index in path)
        {
            current = current.Children.ElementAtOrDefault(index);
            if (current is null) return null;
        }
        return current;
    }
}
