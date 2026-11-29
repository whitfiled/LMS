using Domain.Assignments;
using Domain.Courses;

namespace Domain.Grading;

public class PostPolicy
{
    public long Id { get; private set; }
    public long? CourseId { get; set; }
    public long? AssignmentId { get; set; }
    public long? RootAccountId { get; set; }
    public bool PostManually { get; set; } = false;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Course? Course { get; set; }
    public AbstractAssignment? Assignment { get; set; }
}
