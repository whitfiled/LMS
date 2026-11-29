using Domain.Accounts;

namespace Domain.Rubrics;

public class RubricAssociation
{
    public long Id { get; private set; }
    public long RubricId { get; set; }
    public long ContextId { get; set; }
    public string ContextType { get; set; } = string.Empty;
    public long AssociationId { get; set; }
    public string AssociationType { get; set; } = string.Empty;
    public long? RootAccountId { get; set; }
    public string? Title { get; set; }
    public string? ContextCode { get; set; }
    public string? Url { get; set; }
    public bool? UseForGrading { get; set; }
    public string? SummaryData { get; set; }
    public string Purpose { get; set; } = string.Empty;
    public bool? HideScoreTotal { get; set; }
    public bool? HidePoints { get; set; } = false;
    public bool? Bookmarked { get; set; } = true;
    public bool? HideOutcomeResults { get; set; } = false;
    public RubricAssociationWorkflowState WorkflowState { get; set; } = RubricAssociationWorkflowState.Active;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Rubric Rubric { get; set; } = null!;
    public Account? RootAccount { get; set; }
    public ICollection<RubricAssessment> RubricAssessments { get; } = new List<RubricAssessment>();
}
