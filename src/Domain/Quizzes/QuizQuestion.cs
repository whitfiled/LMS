using Domain.Accounts;
using Domain.Assessments;

namespace Domain.Quizzes;

public class QuizQuestion
{
    public long Id { get; private set; }
    public long QuizId { get; set; }
    public long? QuizGroupId { get; set; }
    public long? AssessmentQuestionId { get; set; }
    public long? RootAccountId { get; set; }
    public string? QuestionData { get; set; }
    public int? AssessmentQuestionVersion { get; set; }
    public int? Position { get; set; }
    public int? DuplicateIndex { get; set; }
    public string? MigrationId { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public QuizQuestionWorkflowState? WorkflowState { get; set; } = QuizQuestionWorkflowState.Active;
    public Quiz Quiz { get; set; } = null!;
    public QuizGroup? QuizGroup { get; set; }
    public Account? RootAccount { get; set; }
    public AssessmentQuestion? AssessmentQuestion { get; set; }
}
