using Domain.Submissions;

namespace Domain.Grading;

public class GradingPeriod
{
    public long Id { get; private set; }
    public long GradingPeriodGroupId { get; set; }
    public string? Title { get; set; }
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
    public DateTimeOffset? CloseDate { get; set; }
    public double? Weight { get; set; }
    public long? RootAccountId { get; set; }
    public GradingPeriodWorkflowState WorkflowState { get; set; } = GradingPeriodWorkflowState.Active;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public GradingPeriodGroup GradingPeriodGroup { get; set; } = null!;
    public ICollection<Submission> Submissions { get; } = new List<Submission>();
    public ICollection<Score> Scores { get; } = new List<Score>();
}
