namespace Domain.Files;

public class Folder
{
    public long Id { get; private set; }
    public long ContextId { get; set; }
    public string ContextType { get; set; } = string.Empty;
    public long? RootAccountId { get; set; }
    public long? ParentFolderId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public int Position { get; set; }
    public FolderWorkflowState WorkflowState { get; set; } = FolderWorkflowState.Visible;
    public bool? Locked { get; set; }
    public DateTimeOffset? LockAt { get; set; }
    public DateTimeOffset? UnlockAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Folder? ParentFolder { get; set; }
    public ICollection<Folder> SubFolders { get; } = new List<Folder>();
    public ICollection<Attachment> FileAttachments { get; } = new List<Attachment>();
}
