using Domain.Accounts;
using Domain.Assignments;
using Domain.Courses;
using Domain.Users;

namespace Domain.Grading;

public class GradingStandard
{
    public long Id { get; private set; }
    public long ContextId { get; set; }
    public string ContextType { get; set; } = string.Empty;
    public long? UserId { get; set; }
    public long? RootAccountId { get; set; }
    public string? Title { get; set; }
    public string? Data { get; set; }
    public string? ContextCode { get; set; }
    public string? MigrationId { get; set; }
    public bool PointsBased { get; set; } = false;
    public decimal ScalingFactor { get; set; } = 1m;
    public int? UsageCount { get; set; }
    public int? Version { get; set; }
    public GradingStandardWorkflowState WorkflowState { get; set; } = GradingStandardWorkflowState.Active;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    // Alternative owners share ContextId/ContextType and need explicit mapping.
    // They are separate from Accounts/Courses selecting this standard.
    public Account? ContextAccount { get; set; }
    public Course? ContextCourse { get; set; }
    public User? User { get; set; }
    public ICollection<Assignment> Assignments { get; } = new List<Assignment>();
    public ICollection<Course> Courses { get; } = new List<Course>();
    public ICollection<Account> Accounts { get; } = new List<Account>();
}
