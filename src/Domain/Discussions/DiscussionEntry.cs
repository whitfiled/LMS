using Domain.Accounts;
using Domain.Files;
using Domain.Users;

namespace Domain.Discussions;

public class DiscussionEntry
{
    public long Id { get; private set; }
    public long DiscussionTopicId { get; set; }
    public long RootAccountId { get; set; }
    public long? UserId { get; set; }
    public long? EditorId { get; set; }
    public long? AttachmentId { get; set; }
    public long? ParentId { get; set; }
    public long? RootEntryId { get; set; }
    public long? QuotedEntryId { get; set; }
    public long? PinnedById { get; set; }
    public string? Message { get; set; }
    public string? MigrationId { get; set; }
    public string? PinType { get; set; }
    public string? LtiId { get; set; }
    public int? Depth { get; set; }
    public int? RatingCount { get; set; }
    public int? RatingSum { get; set; }
    public bool Legacy { get; set; } = true;
    public bool IncludeReplyPreview { get; set; }
    public bool IsAnonymousAuthor { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    public DateTimeOffset? EditedAt { get; set; }
    public DiscussionEntryWorkflowState WorkflowState { get; set; } = DiscussionEntryWorkflowState.Active;
    public DiscussionTopic DiscussionTopic { get; set; } = null!;
    public Account RootAccount { get; set; } = null!;
    public User? User { get; set; }
    public User? Editor { get; set; }
    public User? PinnedBy { get; set; }
    public Attachment? Attachment { get; set; }
    public DiscussionEntry? ParentEntry { get; set; }
    public DiscussionEntry? RootEntry { get; set; }
    public DiscussionEntry? QuotedEntry { get; set; }
    public ICollection<DiscussionEntry> DiscussionSubentries { get; } = new List<DiscussionEntry>();
    public ICollection<DiscussionEntry> FlattenedDiscussionSubentries { get; } = new List<DiscussionEntry>();
}
