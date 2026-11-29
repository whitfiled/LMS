using Domain.Outcomes;
using Domain.Users;

namespace Domain.Rubrics;

public class RubricCriterion
{
    public long Id { get; private set; }
    public long RubricId { get; set; }
    public long RootAccountId { get; set; }
    public long? LearningOutcomeId { get; set; }
    public long CreatedById { get; set; }
    public long? DeletedById { get; set; }
    public int Order { get; set; }
    public decimal Points { get; set; }
    public decimal? MasteryPoints { get; set; }
    public string? Description { get; set; }
    public string? LongDescription { get; set; }
    public bool CriterionUseRange { get; set; } = false;
    public bool IgnoreForScoring { get; set; } = false;
    public RubricCriterionWorkflowState WorkflowState { get; set; } = RubricCriterionWorkflowState.Active;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Rubric Rubric { get; set; } = null!;
    public LearningOutcome? LearningOutcome { get; set; }
    public User CreatedBy { get; set; } = null!;
    public User? DeletedBy { get; set; }
}
