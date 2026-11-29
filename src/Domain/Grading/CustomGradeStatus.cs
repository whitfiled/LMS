using Domain.Accounts;
using Domain.Submissions;
using Domain.Users;

namespace Domain.Grading;

public class CustomGradeStatus
{
    public long Id { get; private set; }
    public long RootAccountId { get; set; }
    public long CreatedById { get; set; }
    public long? DeletedById { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string? Icon { get; set; }
    public bool AppliesToSubmissions { get; set; } = true;
    public bool AppliesToFinalGrade { get; set; } = true;
    public bool AllowFinalGradeValue { get; set; } = true;
    public CustomGradeStatusWorkflowState WorkflowState { get; set; } = CustomGradeStatusWorkflowState.Active;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Account RootAccount { get; set; } = null!;
    public User CreatedBy { get; set; } = null!;
    public User? DeletedBy { get; set; }
    public ICollection<Submission> Submissions { get; } = new List<Submission>();
    public ICollection<Score> Scores { get; } = new List<Score>();
}
