using Domain.Accounts;
using Domain.Courses;
using Domain.Groups;

namespace Domain.Pages;

public class Wiki
{
    public long Id { get; private set; }
    public long RootAccountId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? FrontPageUrl { get; set; }
    public bool HasNoFrontPage { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Account RootAccount { get; set; } = null!;
    public Course? Course { get; set; }
    public Group? Group { get; set; }
    public ICollection<WikiPage> WikiPages { get; } = new List<WikiPage>();
}
