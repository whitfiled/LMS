using Domain.Accounts;
using Domain.Files;
using Domain.Pages;
using Domain.Users;

namespace Domain.Groups;

public class Group
{
    public long Id { get; private set; }
    public long ContextId { get; set; }
    public string ContextType { get; set; } = string.Empty;
    public long AccountId { get; set; }
    public long RootAccountId { get; set; }
    public string Uuid { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string? Description { get; set; }
    public long? GroupCategoryId { get; set; }
    public long? WikiId { get; set; }
    public long? LeaderId { get; set; }
    public long? AvatarAttachmentId { get; set; }
    public int? MaxMembership { get; set; }
    public bool? IsPublic { get; set; }
    public string? JoinLevel { get; set; }
    public string? DefaultView { get; set; } = "feed";
    public long? StorageQuota { get; set; }
    public string? MigrationId { get; set; }
    public string? SisSourceId { get; set; }
    public long? SisBatchId { get; set; }
    public string? LtiContextId { get; set; }
    public bool NonCollaborative { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public GroupWorkflowState WorkflowState { get; set; } = GroupWorkflowState.Available;
    public Account Account { get; set; } = null!;
    public Account RootAccount { get; set; } = null!;
    public GroupCategory? GroupCategory { get; set; }
    public Wiki? Wiki { get; set; }
    public User? Leader { get; set; }
    public Attachment? AvatarAttachment { get; set; }
    public ICollection<GroupMembership> GroupMemberships { get; } = new List<GroupMembership>();
}
