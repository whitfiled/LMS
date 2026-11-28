using Domain.Accounts;
using Domain.Assignments;

namespace Domain.Quizzes;

public class Quiz
{
    public long Id { get; private set; }
    public long ContextId { get; set; }
    public string ContextType { get; set; } = string.Empty;
    public long? RootAccountId { get; set; }
    public long? AssignmentId { get; set; }
    public long? AssignmentGroupId { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? QuizData { get; set; }
    public double? PointsPossible { get; set; }
    public int? TimeLimit { get; set; }
    public int? AllowedAttempts { get; set; }
    public int? QuestionCount { get; set; }
    public int? UnpublishedQuestionCount { get; set; } = 0;
    public string? QuizType { get; set; }
    public string? ScoringPolicy { get; set; }
    public string? HideResults { get; set; }
    public string? AccessCode { get; set; }
    public string? IpFilter { get; set; }
    public string? MigrationId { get; set; }
    public bool ShuffleAnswers { get; set; }
    public bool CouldBeLocked { get; set; }
    public bool AnonymousSubmissions { get; set; }
    public bool OneQuestionAtATime { get; set; }
    public bool CantGoBack { get; set; }
    public bool OnlyVisibleToOverrides { get; set; }
    public bool OneTimeResults { get; set; }
    public bool ShowCorrectAnswersLastAttempt { get; set; }
    public bool DisableTimerAutosubmission { get; set; }
    public bool RequireLockdownBrowser { get; set; }
    public bool RequireLockdownBrowserForResults { get; set; }
    public bool RequireLockdownBrowserMonitor { get; set; }
    public bool ShowCorrectAnswers { get; set; } = true;
    public DateTimeOffset? DueAt { get; set; }
    public DateTimeOffset? UnlockAt { get; set; }
    public DateTimeOffset? LockAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    public DateTimeOffset? PublishedAt { get; set; }
    public DateTimeOffset? LastEditedAt { get; set; }
    public DateTimeOffset? ShowCorrectAnswersAt { get; set; }
    public DateTimeOffset? HideCorrectAnswersAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public QuizWorkflowState WorkflowState { get; set; } = QuizWorkflowState.Created;
    public Account? RootAccount { get; set; }
    public AbstractAssignment? Assignment { get; set; }
    public AssignmentGroup? AssignmentGroup { get; set; }
    public ICollection<QuizGroup> QuizGroups { get; } = new List<QuizGroup>();
    public ICollection<QuizQuestion> QuizQuestions { get; } = new List<QuizQuestion>();
    public ICollection<QuizSubmission> QuizSubmissions { get; } = new List<QuizSubmission>();
}
