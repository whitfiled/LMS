using Domain.Accounts;
using Domain.Quizzes;

namespace Domain.Assessments;

public class AssessmentQuestion
{
    public long Id { get; private set; }
    public long? AssessmentQuestionBankId { get; set; }
    public long? RootAccountId { get; set; }
    public string? Name { get; set; }
    public string? QuestionData { get; set; }
    public int? Position { get; set; }
    public string? MigrationId { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public AssessmentQuestionWorkflowState? WorkflowState { get; set; } = AssessmentQuestionWorkflowState.Active;
    public AssessmentQuestionBank? AssessmentQuestionBank { get; set; }
    public Account? RootAccount { get; set; }
    public ICollection<QuizQuestion> QuizQuestions { get; } = new List<QuizQuestion>();
}
