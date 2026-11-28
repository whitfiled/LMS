using Domain.Accounts;
using Domain.Users;

namespace Domain.Pages;

public class WikiPage
{
    public long Id { get; private set; }
    public long WikiId { get; set; }
    public long RootAccountId { get; set; }
    public long? UserId { get; set; }
    public long ContextId { get; set; }
    public string ContextType { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Body { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? EditingRoles { get; set; }
    public WikiPageWorkflowState WorkflowState { get; set; } = WikiPageWorkflowState.Active;
    public DateTimeOffset? RevisedAt { get; set; }
    public DateTimeOffset? PublishAt { get; set; }
    public DateTimeOffset? TodoDate { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Wiki Wiki { get; set; } = null!;
    public Account RootAccount { get; set; } = null!;
    public User? User { get; set; }
}
