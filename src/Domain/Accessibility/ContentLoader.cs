namespace Domain.Accessibility;

public sealed class ContentLoader
{
    public ContentLoader(string content) => Content = content;
    public string Content { get; }
    public string FullDocument => Content;
    public AccessibilityNode? ExtractElementFromContent(IEnumerable<int> path) => AccessibilityDocument.AtPath(Content, path);
    public string GeneratePreviewHtml(AccessibilityNode element) => element.ToString();
}

