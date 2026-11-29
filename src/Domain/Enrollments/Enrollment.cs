using Domain.Accounts;
using Domain.Authentication;
using Domain.Courses;
using Domain.Grading;
using Domain.Roles;
using Domain.Users;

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
    public EnrollmentWorkflowState WorkflowState { get; set; } = EnrollmentWorkflowState.Invited;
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
}
