using Domain.Accounts;
using Domain.Authentication;
using Domain.Courses;
using Domain.Grading;
using Domain.Roles;
using Domain.Users;
using Domain.Validation;

namespace Domain.Enrollments;

public abstract class Enrollment
{
    public long Id { get; private set; }
    public string Uuid { get; set; } = string.Empty;
    public long UserId { get; set; }
    public long CourseId { get; set; }
    public long CourseSectionId { get; set; }
    public long RootAccountId { get; set; }
    public long RoleId { get; set; }
    public long? SisPseudonymId { get; set; }
    public long? AssociatedUserId { get; set; }
    public bool SelfEnrolled { get; set; }
    public bool LimitPrivilegesToCourseSection { get; set; }
    public EnrollmentWorkflowState WorkflowState { get; private set; } = EnrollmentWorkflowState.Invited;
    public DateTimeOffset? StartAt { get; set; }
    public DateTimeOffset? EndAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public User User { get; set; } = null!;
    public Course Course { get; set; } = null!;
    public CourseSection CourseSection { get; set; } = null!;
    public Account RootAccount { get; set; } = null!;
    public Role Role { get; set; } = null!;
    public Pseudonym? SisPseudonym { get; set; }
    public User? AssociatedUser { get; set; }
    public ICollection<Score> Scores { get; } = new List<Score>();

    public DomainValidationResult Validate()
    {
        var errors = new List<string>();
        if (UserId <= 0) errors.Add("Enrollment user is required.");
        if (CourseId <= 0) errors.Add("Enrollment course is required.");
        if (CourseSectionId <= 0) errors.Add("Enrollment course section is required.");
        if (RootAccountId <= 0) errors.Add("Enrollment root account is required.");
        if (RoleId <= 0) errors.Add("Enrollment role is required.");
        if (StartAt.HasValue && EndAt.HasValue && StartAt > EndAt)
            errors.Add("Enrollment start time cannot be after its end time.");
        if (Course?.Id > 0 && CourseId != Course.Id)
            errors.Add("Enrollment and course ownership must match.");
        if (RootAccountId > 0 && Course?.RootAccountId > 0 && RootAccountId != Course.RootAccountId)
            errors.Add("Enrollment and course root-account ownership must match.");
        if (Role?.Id > 0 && RoleId != Role.Id)
            errors.Add("Enrollment and role ownership must match.");
        if (Role?.RootAccountId is > 0 && RootAccountId != Role.RootAccountId)
            errors.Add("Enrollment and role root-account ownership must match.");
        if (CourseSection is not null)
        {
            if (CourseSection.Id > 0 && CourseSectionId != CourseSection.Id)
                errors.Add("Enrollment and course-section identity must match.");
            if (CourseSection.CourseId > 0 && CourseId != CourseSection.CourseId)
                errors.Add("Enrollment and course-section course ownership must match.");
            if (CourseSection.RootAccountId > 0 && RootAccountId != CourseSection.RootAccountId)
                errors.Add("Enrollment and course-section root-account ownership must match.");
            if (CourseSection.WorkflowState == CourseSectionState.Deleted)
                errors.Add("Deleted course sections cannot activate enrollments.");
        }
        if (this is ObserverEnrollment && (AssociatedUserId is null or <= 0 || AssociatedUserId == UserId))
            errors.Add("Observer enrollments require a distinct associated user.");
        if (this is not ObserverEnrollment && AssociatedUserId is not null)
            errors.Add("Only observer enrollments may specify an associated user.");
        if (this is StudentEnrollment && Role is not null && Role.BaseRoleType is not (RoleBaseType.StudentEnrollment or RoleBaseType.NoPermissions))
            errors.Add("Student enrollments require a student role.");
        if (this is StudentViewEnrollment && Role is not null && Role.BaseRoleType is not (RoleBaseType.StudentEnrollment or RoleBaseType.NoPermissions))
            errors.Add("Student-view enrollments require a student role.");
        if (this is TeacherEnrollment && Role is not null && Role.BaseRoleType != RoleBaseType.TeacherEnrollment)
            errors.Add("Teacher enrollments require a teacher role.");
        if (this is TaEnrollment && Role is not null && Role.BaseRoleType != RoleBaseType.TaEnrollment)
            errors.Add("TA enrollments require a TA role.");
        if (this is DesignerEnrollment && Role is not null && Role.BaseRoleType != RoleBaseType.DesignerEnrollment)
            errors.Add("Designer enrollments require a designer role.");
        if (this is ObserverEnrollment && Role is not null && Role.BaseRoleType != RoleBaseType.ObserverEnrollment)
            errors.Add("Observer enrollments require an observer role.");
        return DomainValidationResult.Failure(errors);
    }

    public bool TryActivate(out string error)
    {
        if (WorkflowState is not (EnrollmentWorkflowState.Invited or EnrollmentWorkflowState.CreationPending or EnrollmentWorkflowState.Inactive))
        {
            error = "Only invited, creation-pending, or inactive enrollments can be activated.";
            return false;
        }

        var validation = Validate();
        if (!validation.IsValid)
        {
            error = validation.Errors[0];
            return false;
        }

        WorkflowState = EnrollmentWorkflowState.Active;
        error = string.Empty;
        return true;
    }

    public bool TryComplete(DateTimeOffset completedAt, out string error)
    {
        if (WorkflowState != EnrollmentWorkflowState.Active)
        {
            error = "Only active enrollments can be completed.";
            return false;
        }

        WorkflowState = EnrollmentWorkflowState.Completed;
        CompletedAt ??= completedAt;
        error = string.Empty;
        return true;
    }

    public bool TryReject(out string error)
    {
        if (WorkflowState is not (EnrollmentWorkflowState.Invited or EnrollmentWorkflowState.CreationPending))
        {
            error = "Only invited or creation-pending enrollments can be rejected.";
            return false;
        }

        WorkflowState = EnrollmentWorkflowState.Rejected;
        error = string.Empty;
        return true;
    }

    public bool TryDelete(out string error)
    {
        if (WorkflowState == EnrollmentWorkflowState.Deleted)
        {
            error = "The enrollment is already deleted.";
            return false;
        }

        WorkflowState = EnrollmentWorkflowState.Deleted;
        error = string.Empty;
        return true;
    }
}
