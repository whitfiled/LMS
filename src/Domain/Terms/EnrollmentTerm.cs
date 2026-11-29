using Domain.Accounts;
using Domain.Courses;
using Domain.Grading;

namespace Domain.Terms;

public class EnrollmentTerm
{
    public long Id { get; private set; }
    public long RootAccountId { get; set; }
    public long? GradingPeriodGroupId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? SisSourceId { get; set; }
    public DateTimeOffset? StartAt { get; set; }
    public DateTimeOffset? EndAt { get; set; }
    public EnrollmentTermState WorkflowState { get; set; } = EnrollmentTermState.Active;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Account RootAccount { get; set; } = null!;
    public ICollection<Course> Courses { get; } = new List<Course>();
    public ICollection<CourseSection> CourseSections { get; } = new List<CourseSection>();
    public GradingPeriodGroup? GradingPeriodGroup { get; set; }
}
