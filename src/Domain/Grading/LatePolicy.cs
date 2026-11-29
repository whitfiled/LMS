using Domain.Courses;

namespace Domain.Grading;

public class LatePolicy
{
    public long Id { get; private set; }
    public long CourseId { get; set; }
    public long? RootAccountId { get; set; }
    public bool MissingSubmissionDeductionEnabled { get; set; } = false;
    public decimal MissingSubmissionDeduction { get; set; } = 100m;
    public bool LateSubmissionDeductionEnabled { get; set; } = false;
    public decimal LateSubmissionDeduction { get; set; } = 0m;
    public string LateSubmissionInterval { get; set; } = "day";
    public bool LateSubmissionMinimumPercentEnabled { get; set; } = false;
    public decimal LateSubmissionMinimumPercent { get; set; } = 0m;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Course Course { get; set; } = null!;
}
