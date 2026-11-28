using Domain.Accounts;
using Domain.Assignments;

namespace Domain.Groups;

public class GroupCategory
{
    public long Id { get; private set; }
    public long ContextId { get; set; }
    public string ContextType { get; set; } = string.Empty;
    public long RootAccountId { get; set; }
    public string? Name { get; set; }
    public string? Role { get; set; }
    public string? SelfSignup { get; set; }
    public int? GroupLimit { get; set; }
    public string? AutoLeader { get; set; }
    public string? SisSourceId { get; set; }
    public long? SisBatchId { get; set; }
    public bool NonCollaborative { get; set; }
    public DateTimeOffset? SelfSignupEndAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public Account RootAccount { get; set; } = null!;
    public ICollection<Group> Groups { get; } = new List<Group>();
    public ICollection<Assignment> Assignments { get; } = new List<Assignment>();
}
