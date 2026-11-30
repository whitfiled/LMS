using Domain.Assignments;
using Domain.Courses;
using Domain.Validation;

namespace Domain.Grading;

public static class GradingValidation
{
    private static readonly HashSet<string> ValidGradingTypes =
        ["points", "percent", "letter_grade", "gpa_scale", "pass_fail", "not_graded"];

    public static DomainValidationResult ValidateAssignment(AbstractAssignment assignment)
    {
        var errors = new List<string>();
        if (assignment.ContextId <= 0 || !string.Equals(assignment.ContextType, "Course", StringComparison.Ordinal))
            errors.Add("Assignments must be owned by a Course.");
        if (string.IsNullOrWhiteSpace(assignment.Title))
            errors.Add("Assignment title is required.");
        if (!ValidGradingTypes.Contains(assignment.GradingType))
            errors.Add("Assignment grading type is invalid.");
        if (assignment.PointsPossible.HasValue && !double.IsFinite(assignment.PointsPossible.Value))
            errors.Add("Assignment points possible must be finite.");
        if (assignment.PointsPossible is < 0)
            errors.Add("Assignment points possible cannot be negative.");
        if (assignment.AllowedAttempts is <= 0 and not -1)
            errors.Add("Allowed attempts must be positive, null, or -1 for unlimited attempts.");
        if (assignment.UnlockAt.HasValue && assignment.LockAt.HasValue && assignment.UnlockAt > assignment.LockAt)
            errors.Add("Assignment unlock time cannot be after its lock time.");
        if (assignment.DueAt.HasValue && assignment.UnlockAt.HasValue && assignment.DueAt < assignment.UnlockAt)
            errors.Add("Assignment due time cannot be before its unlock time.");
        if (assignment.DueAt.HasValue && assignment.LockAt.HasValue && assignment.DueAt > assignment.LockAt)
            errors.Add("Assignment due time cannot be after its lock time.");
        return DomainValidationResult.Failure(errors);
    }

    public static DomainValidationResult ValidateSubmissionOwnership(
        Domain.Submissions.Submission submission,
        AbstractAssignment assignment)
    {
        var errors = new List<string>();
        if (submission.UserId <= 0)
            errors.Add("Submission user is required.");
        if (submission.CourseId <= 0 || assignment.ContextId != submission.CourseId ||
            !string.Equals(assignment.ContextType, "Course", StringComparison.Ordinal))
            errors.Add("Submission and assignment course ownership must match.");
        if (assignment.Id > 0)
        {
            if (submission.AssignmentId != assignment.Id)
                errors.Add("Submission and assignment ownership must match.");
        }
        else if (!ReferenceEquals(submission.Assignment, assignment))
        {
            errors.Add("Transient submissions must reference the assignment instance being graded.");
        }
        return DomainValidationResult.Failure(errors);
    }

    public static bool IsAttemptAllowed(int? allowedAttempts, int? extraAttempts, int nextAttempt) =>
        nextAttempt > 0 && (allowedAttempts is null || allowedAttempts == -1 ||
            nextAttempt <= allowedAttempts + Math.Max(extraAttempts ?? 0, 0));

    public static DomainValidationResult ValidateCourse(Course course)
    {
        var errors = new List<string>();
        if (course.AccountId <= 0) errors.Add("Course account is required.");
        if (course.RootAccountId < 0) errors.Add("Course root account cannot be negative.");
        if (course.EnrollmentTermId <= 0) errors.Add("Course enrollment term is required.");
        if (string.IsNullOrWhiteSpace(course.Name)) errors.Add("Course name is required.");
        if (string.IsNullOrWhiteSpace(course.CourseCode)) errors.Add("Course code is required.");
        if (string.IsNullOrWhiteSpace(course.Uuid)) errors.Add("Course uuid is required.");
        if (course.StartAt.HasValue && course.ConcludeAt.HasValue && course.StartAt > course.ConcludeAt)
            errors.Add("Course start time cannot be after its conclude time.");
        if (course.Account is not null)
        {
            if (course.Account.Id > 0 && course.AccountId != course.Account.Id)
                errors.Add("Course and account ownership must match.");
            if (course.RootAccountId > 0 && course.Account.RootAccountId is > 0 && course.RootAccountId != course.Account.RootAccountId)
                errors.Add("Course and account root-account ownership must match.");
        }
        if (course.RootAccount is not null && course.RootAccount.Id > 0 && course.RootAccountId > 0 && course.RootAccountId != course.RootAccount.Id)
            errors.Add("Course and root-account ownership must match.");
        if (course.EnrollmentTerm is not null)
        {
            if (course.EnrollmentTerm.Id > 0 && course.EnrollmentTermId != course.EnrollmentTerm.Id)
                errors.Add("Course and enrollment-term ownership must match.");
            if (course.RootAccountId > 0 && course.EnrollmentTerm.RootAccountId > 0 && course.RootAccountId != course.EnrollmentTerm.RootAccountId)
                errors.Add("Course and enrollment-term root-account ownership must match.");
        }
        return DomainValidationResult.Failure(errors);
    }
}
