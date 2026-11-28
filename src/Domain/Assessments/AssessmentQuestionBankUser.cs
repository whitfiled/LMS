using Domain.Users;

namespace Domain.Assessments;

public class AssessmentQuestionBankUser
{
    public long Id { get; private set; }
    public long AssessmentQuestionBankId { get; set; }
    public long UserId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public AssessmentQuestionBank AssessmentQuestionBank { get; set; } = null!;
    public User User { get; set; } = null!;
}
