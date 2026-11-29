using Domain.Accounts;
using Domain.Enrollments;
using Domain.Grading;
using Domain.Pages;
using Domain.Submissions;
using Domain.Terms;

namespace Domain.Courses;

public class Course
{
    public long Id { get; private set; }
    public long AccountId { get; set; }
    public long RootAccountId { get; set; }
    public long EnrollmentTermId { get; set; }
    /// <summary>
    /// Null leaves the course scheme unset so account inheritance can apply.
    /// Zero explicitly selects Canvas's built-in grading scheme.
    /// </summary>
    public long? GradingStandardId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CourseCode { get; set; } = string.Empty;
    public string Uuid { get; set; } = string.Empty;
    public string? SisSourceId { get; set; }
    public string? IntegrationId { get; set; }
    public string? SyllabusBody { get; set; }
    public string? Locale { get; set; }
    public string? TimeZone { get; set; }
    public DateTimeOffset? StartAt { get; set; }
    public DateTimeOffset? ConcludeAt { get; set; }
    public bool RestrictEnrollmentsToCourseDates { get; set; }
    public CourseState WorkflowState { get; set; } = CourseState.Created;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Account Account { get; set; } = null!;
    public Account RootAccount { get; set; } = null!;
    public EnrollmentTerm EnrollmentTerm { get; set; } = null!;
    public ICollection<CourseSection> CourseSections { get; } = new List<CourseSection>();

    public ICollection<Enrollment> Enrollments { get; } = new List<Enrollment>();

    public long? WikiId { get; set; }

    public Wiki? Wiki { get; set; }

    public ICollection<Submission> Submissions { get; } = new List<Submission>();

    public GradingStandard? GradingStandard { get; set; }
    public LatePolicy? LatePolicy { get; set; }
    public ICollection<PostPolicy> PostPolicies { get; } = new List<PostPolicy>();
    public ICollection<GradingPeriodGroup> GradingPeriodGroups { get; } = new List<GradingPeriodGroup>();
}
