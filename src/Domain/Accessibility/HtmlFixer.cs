namespace Domain.Accessibility.Issue;

public sealed class HtmlFixer
{
    private readonly Func<string,string> _fix;
    public HtmlFixer(Func<string,string> fix) => _fix = fix;
    public string Apply(string html) => _fix(html);
}

