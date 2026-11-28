using Domain.Accounts;

namespace Domain.Quizzes;

public class QuizSubmissionEvent
{
    public long Id { get; private set; }
    public long QuizSubmissionId { get; set; }
    public int Attempt { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string? EventData { get; set; }
    public DateTimeOffset? ClientTimestamp { get; set; }
    public long? RootAccountId { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public QuizSubmission QuizSubmission { get; set; } = null!;
    public Account? RootAccount { get; set; }
}
