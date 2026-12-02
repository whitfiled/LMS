using System.Xml.Linq;

namespace Domain.Accessibility;

public static class NokogiriMethods
{
    public static XDocument ParseHtmlContent(string html) => AccessibilityDocument.Parse(html);
    public static AccessibilityNode? FindElementAtPath(string html, IEnumerable<int> path) => AccessibilityDocument.AtPath(html, path);
    public static IEnumerable<AccessibilityNode> WalkDomTree(AccessibilityNode node) => new[] { node }.Concat(node.Children.SelectMany(WalkDomTree));
}

