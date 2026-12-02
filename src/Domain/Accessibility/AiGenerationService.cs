namespace Domain.Accessibility;

public sealed class AiGenerationService
{
    public const int MaxAltTextLength = 200;
    public string? GenerateAltText(string? source) => string.IsNullOrWhiteSpace(source) ? null : source.Trim();
    public string? GenerateTableCaption(string? source) => string.IsNullOrWhiteSpace(source) ? null : source.Trim();
}
