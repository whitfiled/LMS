using Domain.Accounts;
using Domain.Users;

namespace Domain.Files;

public class Attachment
{
    public long Id { get; private set; }
    public string Uuid { get; set; } = string.Empty;
    public long ContextId { get; set; }
    public string ContextType { get; set; } = string.Empty;
    public long? RootAccountId { get; set; }
    public long? UserId { get; set; }
    public long? FolderId { get; set; }
    public long? RootAttachmentId { get; set; }
    public long? ReplacementAttachmentId { get; set; }
    public string? Filename { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string? ContentType { get; set; }
    public long? Size { get; set; }
    public int Position { get; set; }
    public string? Namespace { get; set; }
    public string Category { get; set; } = "uncategorized";
    public string VisibilityLevel { get; set; } = "inherit";
    public string FileState { get; set; } = "available";
    public AttachmentWorkflowState WorkflowState { get; set; } = AttachmentWorkflowState.PendingUpload;
    public bool? Locked { get; set; }
    public DateTimeOffset? LockAt { get; set; }
    public DateTimeOffset? UnlockAt { get; set; }
    public DateTimeOffset? ModifiedAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Account? RootAccount { get; set; }
    public User? User { get; set; }
    public Folder? Folder { get; set; }
    public Attachment? RootAttachment { get; set; }
    public Attachment? ReplacementAttachment { get; set; }
    public ICollection<Attachment> Children { get; } = new List<Attachment>();
    public ICollection<Attachment> ReplacedAttachments { get; } = new List<Attachment>();
}
