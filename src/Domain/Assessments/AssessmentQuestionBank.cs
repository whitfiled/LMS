using Domain.Accounts;
using Domain.Quizzes;

namespace Domain.Assessments;

public class AssessmentQuestionBank
{
    public long Id { get; private set; }
    public long? ContextId { get; set; }
    public string? ContextType { get; set; }
    public long? RootAccountId { get; set; }
    public string? Title { get; set; }
    public string? MigrationId { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public AssessmentQuestionBankWorkflowState WorkflowState { get; set; } = AssessmentQuestionBankWorkflowState.Active;
    public Account? RootAccount { get; set; }
    public ICollection<AssessmentQuestion> AssessmentQuestions { get; } = new List<AssessmentQuestion>();
    public ICollection<AssessmentQuestionBankUser> AssessmentQuestionBankUsers { get; } = new List<AssessmentQuestionBankUser>();
    public ICollection<QuizGroup> QuizGroups { get; } = new List<QuizGroup>();
}
