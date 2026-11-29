using Domain.Accounts;
using Domain.Content;
using Domain.Courses;

namespace Domain.Outcomes;

public class LearningOutcomeGroup
{
    public long Id { get; private set; }
    public long? ContextId { get; set; }
    public string? ContextType { get; set; }
    public long? RootAccountId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? VendorGuid { get; set; }
    public string? MigrationId { get; set; }
    public long? LearningOutcomeGroupId { get; set; }
    public long? RootLearningOutcomeGroupId { get; set; }
    public long? SourceOutcomeGroupId { get; set; }
    public long? OutcomeImportId { get; set; }
    public DateTimeOffset? ArchivedAt { get; set; }
    public LearningOutcomeGroupWorkflowState WorkflowState { get; set; } = LearningOutcomeGroupWorkflowState.Active;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Account? ContextAccount { get; set; }
    public Course? ContextCourse { get; set; }
    public LearningOutcomeGroup? ParentOutcomeGroup { get; set; }
    public LearningOutcomeGroup? RootOutcomeGroup { get; set; }
    public LearningOutcomeGroup? SourceOutcomeGroup { get; set; }
    public ICollection<LearningOutcomeGroup> ChildOutcomeGroups { get; } = new List<LearningOutcomeGroup>();
    public ICollection<LearningOutcomeGroup> DestinationOutcomeGroups { get; } = new List<LearningOutcomeGroup>();
    public ICollection<ContentTag> ChildOutcomeLinks { get; } = new List<ContentTag>();
}
