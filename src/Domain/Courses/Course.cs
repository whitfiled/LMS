using Domain.Accounts;
using Domain.Enrollments;
using Domain.Grading;
using Domain.Pages;
using Domain.Submissions;
using Domain.Terms;
using Domain.Validation;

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
    public CourseState WorkflowState { get; private set; } = CourseState.Created;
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

    public DomainValidationResult Validate() => GradingValidation.ValidateCourse(this);

    public bool TryPublish(out string error)
    {
        if (WorkflowState is not (CourseState.Created or CourseState.Claimed))
        {
            error = "Only created or claimed courses can be published.";
            return false;
        }

        var validation = Validate();
        if (!validation.IsValid)
        {
            error = validation.Errors[0];
            return false;
        }

        WorkflowState = CourseState.Available;
        error = string.Empty;
        return true;
    }

    public bool TryComplete(out string error)
    {
        if (WorkflowState != CourseState.Available)
        {
            error = "Only available courses can be completed.";
            return false;
        }

        WorkflowState = CourseState.Completed;
        error = string.Empty;
        return true;
    }

    public bool TryReopen(out string error)
    {
        if (WorkflowState != CourseState.Completed)
        {
            error = "Only completed courses can be reopened.";
            return false;
        }

        WorkflowState = CourseState.Available;
        error = string.Empty;
        return true;
    }

    public bool TryDelete(out string error)
    {
        if (WorkflowState == CourseState.Deleted)
        {
            error = "The course is already deleted.";
            return false;
        }

        WorkflowState = CourseState.Deleted;
        error = string.Empty;
        return true;
    }
}
