using Domain.Accounts;
using Domain.Assessments;

namespace Domain.Quizzes;

public class QuizGroup
{
    public long Id { get; private set; }
    public long QuizId { get; set; }
    public long? AssessmentQuestionBankId { get; set; }
    public long? RootAccountId { get; set; }
    public string? Name { get; set; }
    public int? PickCount { get; set; }
    public double? QuestionPoints { get; set; }
    public int? Position { get; set; }
    public string? MigrationId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Quiz Quiz { get; set; } = null!;
    public Account? RootAccount { get; set; }
    public AssessmentQuestionBank? AssessmentQuestionBank { get; set; }
    public ICollection<QuizQuestion> QuizQuestions { get; } = new List<QuizQuestion>();
}
