using Domain.Accounts;
using Domain.Assignments;
using Domain.Files;
using Domain.Groups;
using Domain.Users;

namespace Domain.Discussions;

public class DiscussionTopic
{
    public long Id { get; private set; }
    public long ContextId { get; set; }
    public string ContextType { get; set; } = string.Empty;
    public long RootAccountId { get; set; }
    public long? UserId { get; set; }
    public long? EditorId { get; set; }
    public long? AssignmentId { get; set; }
    public long? AttachmentId { get; set; }
    public long? RootTopicId { get; set; }
    public long? GroupCategoryId { get; set; }
    public string? Title { get; set; }
    public string? Message { get; set; }
    public string? DiscussionType { get; set; }
    public string? ContextCode { get; set; }
    public string? MigrationId { get; set; }
    public string? AnonymousState { get; set; }
    public int? Position { get; set; }
    public int ReplyToEntryRequiredCount { get; set; } = 0;
    public string SortOrder { get; set; } = "desc";
    public bool CouldBeLocked { get; set; }
    public bool RequireInitialPost { get; set; }
    public bool Pinned { get; set; }
    public bool Locked { get; set; }
    public bool AllowRating { get; set; }
    public bool OnlyGradersCanRate { get; set; }
    public bool SortByRating { get; set; }
    public bool IsSectionSpecific { get; set; }
    public bool OnlyVisibleToOverrides { get; set; }
    public bool IsAnonymousAuthor { get; set; }
    public bool SortOrderLocked { get; set; }
    public bool Expanded { get; set; }
    public bool ExpandedLocked { get; set; }
    public DateTimeOffset? LastReplyAt { get; set; }
    public DateTimeOffset? DelayedPostAt { get; set; }
    public DateTimeOffset? PostedAt { get; set; }
    public DateTimeOffset? UnlockAt { get; set; }
    public DateTimeOffset? LockAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    public DateTimeOffset? EditedAt { get; set; }
    public DateTimeOffset? TodoDate { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public DiscussionTopicWorkflowState WorkflowState { get; set; } = DiscussionTopicWorkflowState.Active;
    public Account RootAccount { get; set; } = null!;
    public User? User { get; set; }
    public User? Editor { get; set; }
    public Assignment? Assignment { get; set; }
    public Attachment? Attachment { get; set; }
    public DiscussionTopic? RootTopic { get; set; }
    public GroupCategory? GroupCategory { get; set; }
    public ICollection<DiscussionTopic> ChildTopics { get; } = new List<DiscussionTopic>();
    public ICollection<DiscussionEntry> DiscussionEntries { get; } = new List<DiscussionEntry>();
}
