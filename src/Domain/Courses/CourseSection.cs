using Domain.Accounts;
using Domain.Enrollments;
using Domain.Terms;

namespace Domain.Courses;

public class CourseSection
{
    public long Id { get; private set; }
    public long CourseId { get; set; }
    public long RootAccountId { get; set; }
    public long? EnrollmentTermId { get; set; }
    public long? NonxlistCourseId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? SisSourceId { get; set; }
    public string? IntegrationId { get; set; }
    public bool DefaultSection { get; set; }
    public DateTimeOffset? StartAt { get; set; }
    public DateTimeOffset? EndAt { get; set; }
    public bool? RestrictEnrollmentsToSectionDates { get; set; }
    public CourseSectionState WorkflowState { get; set; } = CourseSectionState.Active;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Course Course { get; set; } = null!;
    public Account RootAccount { get; set; } = null!;
    public EnrollmentTerm? EnrollmentTerm { get; set; }
    public Course? NonxlistCourse { get; set; }

    public ICollection<Enrollment> Enrollments { get; } = new List<Enrollment>();
}
