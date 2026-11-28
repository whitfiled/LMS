using Domain.Accounts;
using Domain.Submissions;
using Domain.Users;

namespace Domain.Quizzes;

public class QuizSubmission
{
    public long Id { get; private set; }
    public long QuizId { get; set; }
    public long? UserId { get; set; }
    public long? SubmissionId { get; set; }
    public long? RootAccountId { get; set; }
    public int? QuizVersion { get; set; }
    public int? Attempt { get; set; }
    public int? ExtraAttempts { get; set; }
    public int? ExtraTime { get; set; }
    public double? Score { get; set; }
    public double? KeptScore { get; set; }
    public double? QuizPointsPossible { get; set; }
    public double? ScoreBeforeRegrade { get; set; }
    public int? FudgePoints { get; set; } = 0;
    public string? QuizData { get; set; }
    public string? SubmissionData { get; set; }
    public string? TemporaryUserCode { get; set; }
    public string? ValidationToken { get; set; }
    public bool? ManuallyScored { get; set; }
    public bool? ManuallyUnlocked { get; set; }
    public bool? HasSeenResults { get; set; }
    public bool? WasPreview { get; set; }
    public bool? QuestionReferencesFixed { get; set; }
    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset? EndAt { get; set; }
    public DateTimeOffset? FinishedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public QuizSubmissionWorkflowState WorkflowState { get; set; } = QuizSubmissionWorkflowState.Untaken;
    public Quiz Quiz { get; set; } = null!;
    public User? User { get; set; }
    public Submission? Submission { get; set; }
    public Account? RootAccount { get; set; }
    public ICollection<QuizSubmissionEvent> Events { get; } = new List<QuizSubmissionEvent>();
}
