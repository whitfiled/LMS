using Domain.Accounts;
using Domain.Assignments;
using Domain.Enrollments;

namespace Domain.Grading;

public class Score
{
    public long Id { get; private set; }
    public long EnrollmentId { get; set; }
    public long? GradingPeriodId { get; set; }
    public long? AssignmentGroupId { get; set; }
    public long? RootAccountId { get; set; }
    public long? CustomGradeStatusId { get; set; }
    public bool CourseScore { get; set; } = false;
    public double? CurrentScore { get; set; }
    public double? FinalScore { get; set; }
    public double? UnpostedCurrentScore { get; set; }
    public double? UnpostedFinalScore { get; set; }
    public double? CurrentPoints { get; set; }
    public double? UnpostedCurrentPoints { get; set; }
    public double? FinalPoints { get; set; }
    public double? UnpostedFinalPoints { get; set; }
    public double? OverrideScore { get; set; }
    public ScoreWorkflowState WorkflowState { get; set; } = ScoreWorkflowState.Active;
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public Enrollment Enrollment { get; set; } = null!;
    public GradingPeriod? GradingPeriod { get; set; }
    public AssignmentGroup? AssignmentGroup { get; set; }
    public Account? RootAccount { get; set; }
    public CustomGradeStatus? CustomGradeStatus { get; set; }
    public ScoreMetadata? ScoreMetadata { get; set; }
}
