using Domain.Accounts;
using Domain.Users;

namespace Domain.Groups;

public class GroupMembership
{
    public long Id { get; private set; }
    public long GroupId { get; set; }
    public long UserId { get; set; }
    public long RootAccountId { get; set; }
    public string Uuid { get; set; } = string.Empty;
    public long? SisBatchId { get; set; }
    public bool? Moderator { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public GroupMembershipWorkflowState WorkflowState { get; set; } = GroupMembershipWorkflowState.Accepted;
    public Group Group { get; set; } = null!;
    public User User { get; set; } = null!;
    public Account RootAccount { get; set; } = null!;
}
