using Domain.Accounts;
using Domain.Courses;
using Domain.Terms;

namespace Domain.Grading;

public class GradingPeriodGroup
{
    public long Id { get; private set; }
    public long? AccountId { get; set; }
    public long? CourseId { get; set; }
    public long? RootAccountId { get; set; }
    public string? Title { get; set; }
    public bool? Weighted { get; set; }
    public bool DisplayTotalsForAllGradingPeriods { get; set; } = false;
    public GradingPeriodGroupWorkflowState WorkflowState { get; set; } = GradingPeriodGroupWorkflowState.Active;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    /// <summary>
    /// Owning root account, associated through AccountId rather than RootAccountId.
    /// </summary>
    public Account? RootAccount { get; set; }
    public Course? Course { get; set; }
    public ICollection<GradingPeriod> GradingPeriods { get; } = new List<GradingPeriod>();
    public ICollection<EnrollmentTerm> EnrollmentTerms { get; } = new List<EnrollmentTerm>();
}
