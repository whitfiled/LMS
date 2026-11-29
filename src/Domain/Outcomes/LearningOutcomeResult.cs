using Domain.Accounts;
using Domain.Content;
using Domain.Users;

namespace Domain.Outcomes;

public class LearningOutcomeResult
{
    public long Id { get; private set; }
    public long? ContextId { get; set; }
    public string? ContextType { get; set; }
    public string? ContextCode { get; set; }
    public long? AssociationId { get; set; }
    public string? AssociationType { get; set; }
    public long? ContentTagId { get; set; }
    public long? LearningOutcomeId { get; set; }
    public long? UserId { get; set; }
    public long? ArtifactId { get; set; }
    public string? ArtifactType { get; set; }
    public long? AssociatedAssetId { get; set; }
    public string? AssociatedAssetType { get; set; }
    public long? RootAccountId { get; set; }
    public string? Title { get; set; }
    public string? UserUuid { get; set; }
    public double? Score { get; set; }
    public double? Possible { get; set; }
    public double? OriginalScore { get; set; }
    public double? OriginalPossible { get; set; }
    public double? Percent { get; set; }
    public bool? Mastery { get; set; }
    public bool? OriginalMastery { get; set; }
    public int? Attempt { get; set; }
    public DateTimeOffset? AssessedAt { get; set; }
    public DateTimeOffset? SubmittedAt { get; set; }
    public bool HidePoints { get; set; } = false;
    public bool Hidden { get; set; } = false;
    public LearningOutcomeResultWorkflowState WorkflowState { get; set; } = LearningOutcomeResultWorkflowState.Active;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public User? User { get; set; }
    public LearningOutcome? LearningOutcome { get; set; }
    public ContentTag? Alignment { get; set; }
    public Account? RootAccount { get; set; }
    public ICollection<LearningOutcomeQuestionResult> LearningOutcomeQuestionResults { get; } = new List<LearningOutcomeQuestionResult>();
}
