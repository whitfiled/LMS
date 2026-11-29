using Domain.Accounts;
using Domain.Modules;
using Domain.Outcomes;

namespace Domain.Content;

public class ContentTag
{
    public long Id { get; private set; }
    public long ContextId { get; set; }
    public string ContextType { get; set; } = string.Empty;
    public long RootAccountId { get; set; }
    public long? ContentId { get; set; }
    public string? ContentType { get; set; }
    public long? LearningOutcomeId { get; set; }
    public double? MasteryScore { get; set; }
    public long? RubricAssociationId { get; set; }
    public long? AssociatedAssetId { get; set; }
    public string? AssociatedAssetType { get; set; }
    public long? ContextModuleId { get; set; }
    public string? Title { get; set; }
    public string? Tag { get; set; }
    public string? Url { get; set; }
    public string? Comments { get; set; }
    public string TagType { get; set; } = "default";
    public int? Position { get; set; }
    public int? Indent { get; set; }
    public bool? NewTab { get; set; }
    public string? ContextCode { get; set; }
    public string? MigrationId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public ContentTagWorkflowState WorkflowState { get; set; } = ContentTagWorkflowState.Active;
    public Account RootAccount { get; set; } = null!;
    public ContextModule? ContextModule { get; set; }
    public LearningOutcome? LearningOutcome { get; set; }
    public ICollection<LearningOutcomeResult> LearningOutcomeResults { get; } = new List<LearningOutcomeResult>();
}
